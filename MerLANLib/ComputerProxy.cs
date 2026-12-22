using System;
using System.Collections.Generic;
using System.Text;

using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;
using System.IO;
using System.Web;
using System.Xml;

using Newtonsoft.Json;

using HardwareMonitor;
using HardwareMonitor.Hardware;
using HardwareMonitor.GUI;

namespace MerLANLib
{

    [ServiceContract]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    public class ComputerProxy
    {
        private static Computer _computer;
        private static UpdateVisitor _updateVisitor;
        private static string _computerData = null;
        private static string _sensorData = null;

        static ComputerProxy()
        {
            _updateVisitor = new UpdateVisitor();
            ISettings settings = new PersistentSettings();
            _computer = new Computer(settings);
            _computer.HDDEnabled = true;
            _computer.Open();
            _computer.Accept(_updateVisitor);
            BuildComputerData();
            BuildSensorData();
        }

        //[OperationContract]
        //[WebInvoke(UriTemplate = "*", Method = "*")]
        //public Message ProcessRequestForMessage(Stream messageBody)
        //{
        //    _computer.Accept(_updateVisitor);
        //    BuildSensorData();
        //    WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
        //    Message message = WebOperationContext.Current.CreateTextResponse("Refreshed");
        //    return message;    
        //}

        [WebGet(UriTemplate = "ComputerData")]
        public Message ComputerData() 
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse(_computerData);
            return message;
        }

        [WebGet(UriTemplate = "ComputerData/Xml")]
        public Message ComputerDataXml()
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/xml";
            Message message = WebOperationContext.Current.CreateTextResponse(BuildComputerDataXml());
            return message;
        }

        [WebGet(UriTemplate = "ComputerData/Json")]
        public Message ComputerDataJson()
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/json";
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(BuildComputerDataXml());
            Message message = WebOperationContext.Current.CreateTextResponse(JsonConvert.SerializeXmlNode(xmlDocument.DocumentElement));
            return message;
        }

        [WebGet(UriTemplate = "SensorData")]
        public Message SensorData() 
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse(_sensorData);
            return message;
        }

        [WebGet(UriTemplate = "SensorData/Xml")]
        public Message SensorDataXml()
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/xml";
            Message message = WebOperationContext.Current.CreateTextResponse(BuildSensorDataXml());
            return message;
        }

        [WebGet(UriTemplate = "SensorData/Json")]
        public Message SensorDataJson()
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/json";
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(BuildSensorDataXml());
            Message message = WebOperationContext.Current.CreateTextResponse(JsonConvert.SerializeXmlNode(xmlDocument.DocumentElement));
            return message;
        }

        [WebGet(UriTemplate = "Refresh")] //,
        public Message Refresh()
        {
            _computer.Accept(_updateVisitor);
            BuildSensorData();
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse("Refreshed");
            return message;
        }

        private static void BuildComputerData()
        {
            StringBuilder stringBuilder = new StringBuilder(string.Empty, 10000);

            foreach (IHardware hardware in _computer.Hardware)
            {
                stringBuilder.Append("|");
                stringBuilder.Append(hardware.Identifier.ToString());
                stringBuilder.Append("`");
                stringBuilder.Append(hardware.Name);
                stringBuilder.Append("`");
                stringBuilder.Append(hardware.HardwareType.ToString());

                foreach (ISensor sensor in hardware.Sensors)
                {
                    stringBuilder.Append("~");
                    stringBuilder.Append(sensor.Identifier.ToString());
                    stringBuilder.Append("`");
                    stringBuilder.Append(sensor.Name);
                    stringBuilder.Append("`");
                    stringBuilder.Append(sensor.SensorType.ToString());
                }

            }

            _computerData = stringBuilder.ToString();
        }

        private static string BuildComputerDataXml()
        {
            StringBuilder stringBuilder = new StringBuilder("<ComputerData><Hardwares>", 20000);

            foreach (IHardware hardware in _computer.Hardware)
            {
                stringBuilder.Append("<Hardware identifier=\"");
                stringBuilder.Append(hardware.Identifier.ToString());
                stringBuilder.Append("\" name=\"");
                stringBuilder.Append(hardware.Name);
                stringBuilder.Append("\" type=\"");
                stringBuilder.Append(hardware.HardwareType.ToString());
                stringBuilder.Append("\"><Sensors>");

                foreach (ISensor sensor in hardware.Sensors)
                {
                    stringBuilder.Append("<Sensor identifier=\"");
                    stringBuilder.Append(sensor.Identifier.ToString());
                    stringBuilder.Append("\" name=\"");
                    stringBuilder.Append(sensor.Name);
                    stringBuilder.Append("\" type=\"");
                    stringBuilder.Append(sensor.SensorType.ToString());
                    stringBuilder.Append("\" />");
                }

                stringBuilder.Append("</Sensors></Hardware>");
            }

            stringBuilder.Append("</Hardwares></ComputerData>");
            return stringBuilder.ToString();
        }

        private static void BuildSensorData()
        {
            StringBuilder stringBuilder = new StringBuilder(string.Empty, 10000);

            foreach (IHardware hardware in _computer.Hardware)
            {
                stringBuilder.Append("|");
                stringBuilder.Append(hardware.Identifier);

                foreach (ISensor sensor in hardware.Sensors)
                {
                    stringBuilder.Append("~");
                    stringBuilder.Append(sensor.Identifier);
                    stringBuilder.Append("`");
                    stringBuilder.Append(sensor.Value.ToString());
                    stringBuilder.Append("`");
                    stringBuilder.Append(sensor.Min.ToString());
                    stringBuilder.Append("`");
                    stringBuilder.Append(sensor.Max.ToString());
                }

            }

            _sensorData = stringBuilder.ToString();
        }

        private static string BuildSensorDataXml()
        {
            StringBuilder stringBuilder = new StringBuilder("<SensorData><Hardwares>", 20000);

            foreach (IHardware hardware in _computer.Hardware)
            {
                stringBuilder.Append("<Hardware identifier=\"");
                stringBuilder.Append(hardware.Identifier);
                stringBuilder.Append("\"><Sensors>");

                foreach (ISensor sensor in hardware.Sensors)
                {
                    stringBuilder.Append("<Sensor identifier=\"");
                    stringBuilder.Append(sensor.Identifier);
                    stringBuilder.Append("\" value=\"");
                    stringBuilder.Append(sensor.Value.ToString());
                    stringBuilder.Append("\" min=\"");
                    stringBuilder.Append(sensor.Min.ToString());
                    stringBuilder.Append("\" max=\"");
                    stringBuilder.Append(sensor.Max.ToString());
                    stringBuilder.Append("\" />");
                }

                stringBuilder.Append("</Sensors></Hardware>");
            }

            stringBuilder.Append("</Hardwares></SensorData>");
            return stringBuilder.ToString();
        }

        [WebGet(UriTemplate = "PingStart/{hostName}")]
        public Message PingStart(string hostName) 
        { 
            MyPing.PingStart(hostName);
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse("Ping Started for host '" + hostName + "'");
            return message;
        }

        [WebGet(UriTemplate = "PingGetAvg/{hostName}")]
        public Message PingGetAvg(string hostName) 
        { 
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse(MyPing.PingGetAvg(hostName).ToString());
            return message;
        }

        //public string PingGetErrorMessage(string hostName) { return MyPing.PingGetErrorMessage(hostName); }

        [WebGet(UriTemplate = "PingStop/{hostName}")]
        public Message PingStop(string hostName) 
        { 
            MyPing.PingStop(hostName);
            WebOperationContext.Current.OutgoingResponse.ContentType = "text/plain";
            Message message = WebOperationContext.Current.CreateTextResponse("Ping Stopped for host '" + hostName + "'");
            return message;
        }

        ~ComputerProxy() { _computer.Close(); }
    }

}
