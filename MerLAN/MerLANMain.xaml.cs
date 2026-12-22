using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting;
using System.Net.Sockets;

using System.Threading;

using System.Xml;

using System.Net;
using System.IO;

using HardwareMonitor;
using HardwareMonitor.Hardware;

using MerLANLib;

using WpfDragAndDropSmorgasbord.DragDropFrameworkData;
using WpfDragAndDropSmorgasbord.DragDropFramework;

using MerLANLib.Dashboarding;

namespace MerLAN
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MerLANMain : Window
    {
        // The StringBuffers are used for testing and debug
        public StringBuilder buf0 = new StringBuilder("");
        public StringBuilder buf1 = new StringBuilder("");

        private CanvasDataProvider<Canvas, TextBlock> _canvasTextBlockDataProvider =
            new CanvasDataProvider<Canvas, TextBlock>("CanvasTextBlockObject");
        private CanvasDataProvider<Canvas, DecadeVuMeter> _canvasDecadeVuMeterDataProvider =
            new CanvasDataProvider<Canvas, DecadeVuMeter>("CanvasDecadeVuMeterObject");
        private CanvasDataProvider<Canvas, Dial180East> _canvasDial180EastDataProvider =
            new CanvasDataProvider<Canvas, Dial180East>("CanvasDial180EastObject");
        private CanvasDataProvider<Canvas, Dial180North> _canvasDial180NorthDataProvider =
            new CanvasDataProvider<Canvas, Dial180North>("CanvasDial180NorthObject");
        private CanvasDataProvider<Canvas, Dial180South> _canvasDial180SouthDataProvider =
            new CanvasDataProvider<Canvas, Dial180South>("CanvasDial180SouthObject");
        private CanvasDataProvider<Canvas, Dial180West> _canvasDial180WestDataProvider =
            new CanvasDataProvider<Canvas, Dial180West>("CanvasDial180WestObject");
        private CanvasDataProvider<Canvas, Dial360> _canvasDial360DataProvider =
            new CanvasDataProvider<Canvas, Dial360>("CanvasDial360Object");
        private CanvasDataProvider<Canvas, Dial90East> _canvasDial90EastDataProvider =
            new CanvasDataProvider<Canvas, Dial90East>("CanvasDial90EastObject");
        private CanvasDataProvider<Canvas, Dial90North> _canvasDial90NorthDataProvider =
            new CanvasDataProvider<Canvas, Dial90North>("CanvasDial90NorthObject");
        private CanvasDataProvider<Canvas, Dial90NorthEast> _canvasDial90NorthEastDataProvider =
            new CanvasDataProvider<Canvas, Dial90NorthEast>("CanvasDial90NorthEastObject");
        private CanvasDataProvider<Canvas, Dial90NorthWest> _canvasDial90NorthWestDataProvider =
            new CanvasDataProvider<Canvas, Dial90NorthWest>("CanvasDial90NorthWestObject");
        private CanvasDataProvider<Canvas, Dial90South> _canvasDial90SouthDataProvider =
            new CanvasDataProvider<Canvas, Dial90South>("CanvasDial90SouthObject");
        private CanvasDataProvider<Canvas, Dial90SouthEast> _canvasDial90SouthEastDataProvider =
            new CanvasDataProvider<Canvas, Dial90SouthEast>("CanvasDial90SouthEastObject");
        private CanvasDataProvider<Canvas, Dial90SouthWest> _canvasDial90SouthWestDataProvider =
            new CanvasDataProvider<Canvas, Dial90SouthWest>("CanvasDial90SouthWestObject");
        private CanvasDataProvider<Canvas, Dial90West> _canvasDial90WestDataProvider =
            new CanvasDataProvider<Canvas, Dial90West>("CanvasDial90WestObject");
        private CanvasDataProvider<Canvas, Odometer> _canvasOdometerDataProvider =
            new CanvasDataProvider<Canvas, Odometer>("CanvasOdometerObject");
        private CanvasDataProvider<Canvas, PlainThermometer> _canvasPlainThermometerDataProvider =
            new CanvasDataProvider<Canvas, PlainThermometer>("CanvasPlainThermometerObject");
        private CanvasDataProvider<Canvas, System.Windows.Controls.ProgressBar> _canvasProgressBarDataProvider =
            new CanvasDataProvider<Canvas, System.Windows.Controls.ProgressBar>("CanvasProgressBarObject");
        private CanvasDataProvider<Canvas, WallThermometer> _canvasWallThermometerDataProvider =
            new CanvasDataProvider<Canvas, WallThermometer>("CanvasWallThermometerObject");

        private CanvasDataConsumer<Canvas, TextBlock> _canvasTextBlockDataConsumer =
            new CanvasDataConsumer<Canvas, TextBlock>(new string[] { "CanvasTextBlockObject" });
        private CanvasDataConsumer<Canvas, DecadeVuMeter> _canvasDecadeVuMeterDataConsumer =
            new CanvasDataConsumer<Canvas, DecadeVuMeter>(new string[] { "CanvasDecadeVuMeterObject" });
        private CanvasDataConsumer<Canvas, Dial180East> _canvasDial180EastDataConsumer =
            new CanvasDataConsumer<Canvas, Dial180East>(new string[] { "CanvasDial180EastObject" });
        private CanvasDataConsumer<Canvas, Dial180North> _canvasDial180NorthDataConsumer =
            new CanvasDataConsumer<Canvas, Dial180North>(new string[] { "CanvasDial180NorthObject" });
        private CanvasDataConsumer<Canvas, Dial180South> _canvasDial180SouthDataConsumer =
            new CanvasDataConsumer<Canvas, Dial180South>(new string[] { "CanvasDial180SouthObject" });
        private CanvasDataConsumer<Canvas, Dial180West> _canvasDial180WestDataConsumer =
            new CanvasDataConsumer<Canvas, Dial180West>(new string[] { "CanvasDial180WestObject" });
        private CanvasDataConsumer<Canvas, Dial360> _canvasDial360DataConsumer =
            new CanvasDataConsumer<Canvas, Dial360>(new string[] { "CanvasDial360Object" });
        private CanvasDataConsumer<Canvas, Dial90East> _canvasDial90EastDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90East>(new string[] { "CanvasDial90EastObject" });
        private CanvasDataConsumer<Canvas, Dial90North> _canvasDial90NorthDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90North>(new string[] { "CanvasDial90NorthObject" });
        private CanvasDataConsumer<Canvas, Dial90NorthEast> _canvasDial90NorthEastDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90NorthEast>(new string[] { "CanvasDial90NorthEastObject" });
        private CanvasDataConsumer<Canvas, Dial90NorthWest> _canvasDial90NorthWestDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90NorthWest>(new string[] { "CanvasDial90NorthWestObject" });
        private CanvasDataConsumer<Canvas, Dial90South> _canvasDial90SouthDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90South>(new string[] { "CanvasDial90SouthObject" });
        private CanvasDataConsumer<Canvas, Dial90SouthEast> _canvasDial90SouthEastDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90SouthEast>(new string[] { "CanvasDial90SouthEastObject" });
        private CanvasDataConsumer<Canvas, Dial90SouthWest> _canvasDial90SouthWestDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90SouthWest>(new string[] { "CanvasDial90SouthWestObject" });
        private CanvasDataConsumer<Canvas, Dial90West> _canvasDial90WestDataConsumer =
            new CanvasDataConsumer<Canvas, Dial90West>(new string[] { "CanvasDial90WestObject" });
        private CanvasDataConsumer<Canvas, Odometer> _canvasOdometerDataConsumer =
            new CanvasDataConsumer<Canvas, Odometer>(new string[] { "CanvasOdometerObject" });
        private CanvasDataConsumer<Canvas, PlainThermometer> _canvasPlainThermometerDataConsumer =
            new CanvasDataConsumer<Canvas, PlainThermometer>(new string[] { "CanvasPlainThermometerObject" });
        private CanvasDataConsumer<Canvas, System.Windows.Controls.ProgressBar> _canvasProgressBarDataConsumer =
            new CanvasDataConsumer<Canvas, System.Windows.Controls.ProgressBar>(new string[] { "CanvasProgressBarObject" });
        private CanvasDataConsumer<Canvas, WallThermometer> _canvasWallThermometerDataConsumer =
            new CanvasDataConsumer<Canvas, WallThermometer>(new string[] { "CanvasWallThermometerObject" });

        private const string ConfigFilePath = "MerLAN.xml";

        private List<ComputerGUI> _computerGUIs;
        private List<ThreadComputerGUI> _threadComputerGUIs;
        private List<Thread> _threads;
        private static XmlDocument _xmlDocumentConfig = new XmlDocument();
        private static XmlNode _xmlNodeConfig;

        private DragManager _dragHelperMerLANMainCanvas;
        private DropManager _dropHelperMerLANMainCanvas;

        public static XmlNode XmlNodeConfig
        {
            get { return _xmlNodeConfig; }
        }

        public MerLANMain()
        {
            InitializeComponent();
        }

        private void configUpgrade1()
        {
            XmlNodeList xmlNodeListComputers = _xmlNodeConfig.SelectNodes("Computer");
            XmlNodeList xmlNodeListHardwares;
            XmlNodeList xmlNodeListSensors;
            XmlNode xmlNodeSensors;

            if (xmlNodeListComputers != null && xmlNodeListComputers.Count > 0)
            {
                XmlNode xmlNodeComputers = _xmlDocumentConfig.CreateElement("Computers");

                foreach (XmlNode xmlNodeComputer in xmlNodeListComputers)
                {
                    xmlNodeListHardwares = xmlNodeComputer.SelectNodes("Hardware");

                    if (xmlNodeListHardwares != null && xmlNodeListHardwares.Count > 0)
                    {
                        XmlNode xmlNodeHardwares = _xmlDocumentConfig.CreateElement("Hardwares");

                        foreach (XmlNode xmlNodeHardware in xmlNodeListHardwares)
                        {
                            xmlNodeListSensors = xmlNodeHardware.SelectNodes("Sensor");

                            if (xmlNodeListSensors != null && xmlNodeListSensors.Count > 0)
                            {
                                xmlNodeSensors = _xmlDocumentConfig.CreateElement("Sensors");

                                foreach (XmlNode xmlNodeSensor in xmlNodeListSensors)
                                    xmlNodeSensors.AppendChild(xmlNodeSensor);

                                xmlNodeHardware.AppendChild(xmlNodeSensors);
                            }

                            xmlNodeHardwares.AppendChild(xmlNodeHardware);
                        }

                        xmlNodeComputer.AppendChild(xmlNodeHardwares);
                    }

                    xmlNodeComputers.AppendChild(xmlNodeComputer);
                }

                _xmlNodeConfig.AppendChild(xmlNodeComputers);
            }

            _xmlDocumentConfig.LoadXml(_xmlNodeConfig.OuterXml.Replace("Codeplex.Dashboarding", "MerLANLib.Dashboarding"));
            _xmlNodeConfig = _xmlDocumentConfig.DocumentElement;
        }

        private void MerLANMain_Loaded(object sender, RoutedEventArgs e)
        {
            Cursor cursor = MerLANMainWin.Cursor;
            MerLANMainWin.Cursor = Cursors.AppStarting;

            if (_xmlNodeConfig == null)
            {

                if (System.IO.File.Exists(ConfigFilePath))
                    try { _xmlDocumentConfig.Load(ConfigFilePath); } catch { _xmlDocumentConfig.LoadXml("<Config />"); }
                else
                    _xmlDocumentConfig.LoadXml("<Config />");

                _xmlNodeConfig = _xmlDocumentConfig.DocumentElement;
                configUpgrade1();
            }

            try
            {
                //Open TCP communications channel
                //TcpChannel tcpChannel = new TcpChannel();
                //ChannelServices.RegisterChannel(tcpChannel, false);

                //Establish communication with MerLAN Servers and draw the screen
                ReScan();

                _threadComputerGUIs = new List<ThreadComputerGUI>(_computerGUIs.Count);
                _threads = new List<Thread>(_computerGUIs.Count);
                ThreadComputerGUI threadComputerGUI;
                Thread thread;

                foreach (ComputerGUI computerGUI in _computerGUIs)
                {
                    threadComputerGUI = new ThreadComputerGUI(computerGUI);
                    thread = new Thread(new ThreadStart(threadComputerGUI.Refreh));
                    threadComputerGUI.Thread = thread;
                    thread.Start();
                    Thread.Sleep(1);
                    _threadComputerGUIs.Add(threadComputerGUI);
                    _threads.Add(thread);
                }

            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);  }

            MerLANMainWin.Cursor = cursor;
        }

        private delegate void NoArgDelegate();


        private void MerLANMainWin_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MerLANMainWin.Cursor = Cursors.Wait;

            if (_colorfulFirework != null)
                _colorfulFirework.Stop();

            foreach (ThreadComputerGUI threadComputerGUI in _threadComputerGUIs)
            {
                threadComputerGUI.Stop = true;
                threadComputerGUI.Thread.Interrupt();
                Thread.Sleep(1);
                threadComputerGUI.Thread.Join();
            }

            SaveConfig();

            _threadComputerGUIs.Clear();
            _threadComputerGUIs = null;
            _threads.Clear();
            _threads = null;
        }

        private void SaveConfig()
        {
            XmlNode xmlNodeComputer;
            XmlNode xmlNodeHardware;
            XmlNode xmlNodeSensor;
            XmlNode xmlNodeSoftware;
            XmlAttribute xmlAttribute;
            double canvasLeft;
            double canvasTop;
            double height;
            double width;
            string visualSensorType;

            foreach (ComputerGUI computerGUI in _computerGUIs)
            {
                xmlNodeComputer = _xmlNodeConfig.SelectSingleNode("Computers/Computer[@ip='" + computerGUI.IP + "']");

                if (xmlNodeComputer == null)
                {
                    xmlNodeComputer = _xmlDocumentConfig.CreateElement("Computer");
                    XmlNode xmlNodeComputers = _xmlNodeConfig.SelectSingleNode("Computers");

                    if (xmlNodeComputers == null)
                    {
                        xmlNodeComputers = _xmlDocumentConfig.CreateElement("Computers");
                        _xmlNodeConfig.AppendChild(xmlNodeComputers);
                    }
                    xmlNodeComputers.AppendChild(xmlNodeComputer);
                }

                xmlNodeComputer.Attributes.RemoveAll();
                xmlAttribute = _xmlDocumentConfig.CreateAttribute("ip");
                xmlAttribute.Value = computerGUI.IP;
                xmlNodeComputer.Attributes.Append(xmlAttribute);
                xmlAttribute = _xmlDocumentConfig.CreateAttribute("name");
                xmlAttribute.Value = computerGUI.Name;
                xmlNodeComputer.Attributes.Append(xmlAttribute);

                if (computerGUI.TextBlock != null)
                {
                    canvasLeft = Canvas.GetLeft(computerGUI.TextBlock);
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvasleft");
                    xmlAttribute.Value = canvasLeft.ToString();
                    xmlNodeComputer.Attributes.Append(xmlAttribute);
                    canvasTop = Canvas.GetTop(computerGUI.TextBlock);
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvastop");
                    xmlAttribute.Value = canvasTop.ToString();
                    xmlNodeComputer.Attributes.Append(xmlAttribute);
                    height = computerGUI.TextBlock.Height;
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("height");
                    xmlAttribute.Value = height.ToString();
                    xmlNodeComputer.Attributes.Append(xmlAttribute);
                    width = computerGUI.TextBlock.Width;
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("width");
                    xmlAttribute.Value = width.ToString();
                    xmlNodeComputer.Attributes.Append(xmlAttribute);
                }

                xmlAttribute = _xmlDocumentConfig.CreateAttribute("enabled");
                xmlAttribute.Value = computerGUI.Enabled.ToString();
                xmlNodeComputer.Attributes.Append(xmlAttribute);

                foreach (HardwareGUI hardwareGUI in computerGUI.HardwareGUIs)
                {
                    xmlNodeHardware = xmlNodeComputer.SelectSingleNode("Hardwares/Hardware[@identifier='" + hardwareGUI.Identifier + "']");

                    if (xmlNodeHardware == null)
                    {
                        xmlNodeHardware = _xmlDocumentConfig.CreateElement("Hardware");
                        XmlNode xmlNodeHardwares = xmlNodeComputer.SelectSingleNode("Hardwares");

                        if (xmlNodeHardwares == null)
                        {
                            xmlNodeHardwares = _xmlDocumentConfig.CreateElement("Hardwares");
                            xmlNodeComputer.AppendChild(xmlNodeHardwares);
                        }

                        xmlNodeHardwares.AppendChild(xmlNodeHardware);
                    }

                    xmlNodeHardware.Attributes.RemoveAll();
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("identifier");
                    xmlAttribute.Value = hardwareGUI.Identifier;
                    xmlNodeHardware.Attributes.Append(xmlAttribute);
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("name");
                    xmlAttribute.Value = hardwareGUI.Name;
                    xmlNodeHardware.Attributes.Append(xmlAttribute);

                    if (hardwareGUI.TextBlock != null)
                    {
                        canvasLeft = Canvas.GetLeft(hardwareGUI.TextBlock);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvasleft");
                        xmlAttribute.Value = canvasLeft.ToString();
                        xmlNodeHardware.Attributes.Append(xmlAttribute);
                        canvasTop = Canvas.GetTop(hardwareGUI.TextBlock);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvastop");
                        xmlAttribute.Value = canvasTop.ToString();
                        xmlNodeHardware.Attributes.Append(xmlAttribute);
                        height = hardwareGUI.TextBlock.Height;
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("height");
                        xmlAttribute.Value = height.ToString();
                        xmlNodeHardware.Attributes.Append(xmlAttribute);
                        width = hardwareGUI.TextBlock.Width;
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("width");
                        xmlAttribute.Value = width.ToString();
                        xmlNodeHardware.Attributes.Append(xmlAttribute);
                    }

                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("enabled");
                    xmlAttribute.Value = hardwareGUI.Enabled.ToString();
                    xmlNodeHardware.Attributes.Append(xmlAttribute);

                    foreach (SensorGUI sensorGUI in hardwareGUI.SensorGUIs)
                    {
                        xmlNodeSensor = xmlNodeHardware.SelectSingleNode("Sensors/Sensor[@identifier='" + sensorGUI.Identifier + "']");

                        if (xmlNodeSensor == null)
                        {
                            xmlNodeSensor = _xmlDocumentConfig.CreateElement("Sensor");
                            XmlNode xmlNodeSensors = xmlNodeHardware.SelectSingleNode("Sensors");

                            if (xmlNodeSensors == null)
                            {
                                xmlNodeSensors = _xmlDocumentConfig.CreateElement("Sensors");
                                xmlNodeHardware.AppendChild(xmlNodeSensors);
                            }

                            xmlNodeSensors.AppendChild(xmlNodeSensor);
                        }

                        xmlNodeSensor.Attributes.RemoveAll();
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("identifier");
                        xmlAttribute.Value = sensorGUI.Identifier;
                        xmlNodeSensor.Attributes.Append(xmlAttribute);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("name");
                        xmlAttribute.Value = sensorGUI.Name;
                        xmlNodeSensor.Attributes.Append(xmlAttribute);

                        if (sensorGUI.VisualSensor != null)
                        {
                            canvasLeft = Canvas.GetLeft(sensorGUI.VisualSensor);
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvasleft");
                            xmlAttribute.Value = canvasLeft.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            canvasTop = Canvas.GetTop(sensorGUI.VisualSensor);
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvastop");
                            xmlAttribute.Value = canvasTop.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            height = sensorGUI.VisualSensor.Height;
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("height");
                            xmlAttribute.Value = height.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            width = sensorGUI.VisualSensor.Width;
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("width");
                            xmlAttribute.Value = width.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            visualSensorType = sensorGUI.VisualSensor.GetType().FullName;
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("visualsensortype");
                            xmlAttribute.Value = visualSensorType;
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                        }

                        if (sensorGUI.TextBlock != null)
                        {
                            height = sensorGUI.TextBlock.Height;
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("tb.height");
                            xmlAttribute.Value = height.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            width = sensorGUI.TextBlock.Width;
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("tb.width");
                            xmlAttribute.Value = width.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            canvasLeft = Canvas.GetLeft(sensorGUI.TextBlock);
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("tb.canvasleft");
                            xmlAttribute.Value = canvasLeft.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                            canvasTop = Canvas.GetTop(sensorGUI.TextBlock);
                            xmlAttribute = _xmlDocumentConfig.CreateAttribute("tb.canvastop");
                            xmlAttribute.Value = canvasTop.ToString();
                            xmlNodeSensor.Attributes.Append(xmlAttribute);
                        }

                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("enabled");
                        xmlAttribute.Value = sensorGUI.Enabled.ToString();
                        xmlNodeSensor.Attributes.Append(xmlAttribute);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("textbox.hidden");
                        xmlAttribute.Value = sensorGUI.TextboxHidden.ToString();
                        xmlNodeSensor.Attributes.Append(xmlAttribute);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("sensor.hidden");
                        xmlAttribute.Value = sensorGUI.SensorHidden.ToString();
                        xmlNodeSensor.Attributes.Append(xmlAttribute);
                    }

                }

                foreach (SoftwareGUI softwareGUI in computerGUI.SoftwareGUIs)
                {
                    xmlNodeSoftware = xmlNodeComputer.SelectSingleNode("Softwares/Software[@identifier='" + softwareGUI.Identifier + "']");

                    if (xmlNodeSoftware == null)
                    {
                        xmlNodeSoftware = _xmlDocumentConfig.CreateElement("Software");
                        XmlNode xmlNodeSoftwares = xmlNodeComputer.SelectSingleNode("Softwares");

                        if (xmlNodeSoftwares == null)
                        {
                            xmlNodeSoftwares = _xmlDocumentConfig.CreateElement("Softwares");
                            xmlNodeComputer.AppendChild(xmlNodeSoftwares);
                        }

                        xmlNodeSoftwares.AppendChild(xmlNodeSoftware);
                    }

                    xmlNodeSoftware.Attributes.RemoveAll();
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("identifier");
                    xmlAttribute.Value = softwareGUI.Identifier;
                    xmlNodeSoftware.Attributes.Append(xmlAttribute);
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("name");
                    xmlAttribute.Value = softwareGUI.Name;
                    xmlNodeSoftware.Attributes.Append(xmlAttribute);
                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("type");
                    xmlAttribute.Value = softwareGUI.SoftwareType.ToString();
                    xmlNodeSoftware.Attributes.Append(xmlAttribute);

                    if (softwareGUI.TextBlock != null)
                    {
                        canvasLeft = Canvas.GetLeft(softwareGUI.TextBlock);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvasleft");
                        xmlAttribute.Value = canvasLeft.ToString();
                        xmlNodeSoftware.Attributes.Append(xmlAttribute);
                        canvasTop = Canvas.GetTop(softwareGUI.TextBlock);
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("canvastop");
                        xmlAttribute.Value = canvasTop.ToString();
                        xmlNodeSoftware.Attributes.Append(xmlAttribute);
                        height = softwareGUI.TextBlock.Height;
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("height");
                        xmlAttribute.Value = height.ToString();
                        xmlNodeSoftware.Attributes.Append(xmlAttribute);
                        width = softwareGUI.TextBlock.Width;
                        xmlAttribute = _xmlDocumentConfig.CreateAttribute("width");
                        xmlAttribute.Value = width.ToString();
                        xmlNodeSoftware.Attributes.Append(xmlAttribute);
                    }

                    xmlAttribute = _xmlDocumentConfig.CreateAttribute("enabled");
                    xmlAttribute.Value = softwareGUI.Enabled.ToString();
                    xmlNodeSoftware.Attributes.Append(xmlAttribute);
                }

            }

            if (System.IO.File.Exists(ConfigFilePath))
                System.IO.File.Delete(ConfigFilePath);

            _xmlDocumentConfig.Save(ConfigFilePath);
        }

        private void buttonReScan_Click(object sender, RoutedEventArgs e)
        {
            Cursor cursor = MerLANMainWin.Cursor;
            MerLANMainWin.Cursor = Cursors.Wait;

            if (_colorfulFirework != null)
                _colorfulFirework.Stop();

            foreach (ThreadComputerGUI threadComputerGUI2 in _threadComputerGUIs)
            {
                threadComputerGUI2.Stop = true;
                threadComputerGUI2.Thread.Interrupt();
                Thread.Sleep(1);
                threadComputerGUI2.Thread.Join();
            }

            _threadComputerGUIs.Clear();
            _threadComputerGUIs = null;
            _threads.Clear();
            _threads = null;

            if (System.IO.File.Exists(ConfigFilePath))
                try { _xmlDocumentConfig.Load(ConfigFilePath); }
                catch { _xmlDocumentConfig.LoadXml("<Config />"); }
            else
                _xmlDocumentConfig.LoadXml("<Config />");

            _xmlNodeConfig = _xmlDocumentConfig.DocumentElement;

            //Establish communication with MerLAN Servers and draw the screen
            ReScan();

            _threadComputerGUIs = new List<ThreadComputerGUI>(_computerGUIs.Count);
            _threads = new List<Thread>(_computerGUIs.Count);
            ThreadComputerGUI threadComputerGUI;
            Thread thread;

            foreach (ComputerGUI computerGUI in _computerGUIs)
            {
                threadComputerGUI = new ThreadComputerGUI(computerGUI);
                thread = new Thread(new ThreadStart(threadComputerGUI.Refreh));
                threadComputerGUI.Thread = thread;
                thread.Start();
                Thread.Sleep(1);
                _threadComputerGUIs.Add(threadComputerGUI);
                _threads.Add(thread);
            }

            MerLANMainWin.Cursor = cursor;
        }

        private ColorfulFireworks.ColorfulFireworks _colorfulFirework;

        private void ReScan()
        {
            //Clear the screen
            MerLANMainCanvas.Children.Clear();
            _colorfulFirework = new ColorfulFireworks.ColorfulFireworks(this);
            _colorfulFirework.Margin = new Thickness(0, 0, 0, 0);
            _colorfulFirework.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            _colorfulFirework.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MerLANMainCanvas.Children.Add(_colorfulFirework);

            //Get the computers to try on the network
            NetworkBrowser networkBrowser = new NetworkBrowser();
            System.Collections.ArrayList networkComputers = networkBrowser.getNetworkComputers();

            ComputerProxy computerProxy = null;
            _computerGUIs = new List<ComputerGUI>(networkComputers.Count);
            ComputerGUI computerGUINew;
            string ip;
            XmlNode xmlNodeComputer = null;

            //Try to communicate with computers by accessing MerLANPreys to get access to the computers stats remotely
            foreach (string computername in networkComputers)
            {
                IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(computername);
                IPAddress[] addr = ipEntry.AddressList;
                ip = addr[addr.Length - 1].ToString();

                try
                {
                    //computerProxy = (ComputerProxy)Activator.GetObject(typeof(ComputerProxy), "tcp://" + ip + ":8715/ComputerProxy");
                    xmlNodeComputer = _xmlNodeConfig.SelectSingleNode("Computers/Computer[@ip='" + ip + "']");
                    computerGUINew = new ComputerGUI(this, computerProxy, ip, computername, xmlNodeComputer);
                    _computerGUIs.Add(computerGUINew);
                }
                catch (SocketException) { }
                catch (RemotingException) { }

            }

            networkComputers.Clear();
            networkComputers = null;
            int computerTotIndex = 0;
            int hardwareTotIndex = 0;
            int sensorTotIndex = 0;
            int sensorIndex = 0;

            foreach (ComputerGUI computerGUI in _computerGUIs)
            {

                if (computerGUI.Online && computerGUI.Enabled)
                {

                    try
                    {
                        computerGUI.CreateTextBlock(computerTotIndex, hardwareTotIndex);
                        MerLANMainCanvas.Children.Add(computerGUI.TextBlock);
                    }
                    catch (SocketException) { computerGUI.Online = false; }
                    catch (RemotingException) { computerGUI.Online = false; }

                }

                foreach (HardwareGUI hardwareGUI in computerGUI.HardwareGUIs)
                {

                    if (computerGUI.Online && hardwareGUI.Enabled)
                    {

                        try
                        {
                            hardwareGUI.CreateTextBlock(computerTotIndex, hardwareTotIndex);
                            MerLANMainCanvas.Children.Add(hardwareGUI.TextBlock);
                            sensorIndex = 0;
                        }
                        catch (SocketException) { computerGUI.Online = false; }
                        catch (RemotingException) { computerGUI.Online = false; }

                    }

                    foreach (SensorGUI sensorGUI in hardwareGUI.SensorGUIs)
                    {

                        if (computerGUI.Online && sensorGUI.Enabled)
                        {

                            try
                            {
                                sensorGUI.CreateSensor(computerTotIndex, hardwareTotIndex, sensorTotIndex, sensorIndex);
                            }
                            catch (SocketException) { computerGUI.Online = false; }
                            catch (RemotingException) { computerGUI.Online = false; }

                        }

                        sensorIndex++;
                        sensorTotIndex++;
                    }

                    hardwareTotIndex++;
                }

                foreach (SoftwareGUI softwareGUI in computerGUI.SoftwareGUIs)
                {

                    if (computerGUI.Online && softwareGUI.Enabled)
                    {

                        try
                        {
                            softwareGUI.CreateTextBlock(computerTotIndex, hardwareTotIndex);
                            MerLANMainCanvas.Children.Add(softwareGUI.TextBlock);
                        }
                        catch (SocketException) { computerGUI.Online = false; }
                        catch (RemotingException) { computerGUI.Online = false; }

                    }

                    hardwareTotIndex++;
                }

                computerTotIndex++;
            }

            _colorfulFirework.Height = SensorGUI.MaxSensorsHeight + 20;
            _colorfulFirework.Width = SensorGUI.MaxSensorsWidth + 20;
            MerLANMainCanvas.Height = _colorfulFirework.Height;
            MerLANMainCanvas.Width = _colorfulFirework.Width;
            //MerLANMainCanvas.Height = SensorGUI.MaxSensorsHeight + 20;
            //MerLANMainCanvas.Width = SensorGUI.MaxSensorsWidth + 20;

            //Create the Title
            TextBlock textBlock = new TextBlock();
            textBlock.Name = "textBlockTitle";
            textBlock.Text = "MerLAN";
            textBlock.Background = new SolidColorBrush(Colors.Black);
            textBlock.Foreground = new SolidColorBrush(Colors.Orange);
            textBlock.FontSize = 24;
            textBlock.Height = 30;
            textBlock.Width = 90;
            Canvas.SetLeft(textBlock, (MerLANMainCanvas.Width - textBlock.Width) / 2);
            Canvas.SetTop(textBlock, 0);
            textBlock.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            textBlock.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            MerLANMainCanvas.Children.Add(textBlock);

            Button buttonReScan = new Button();
            buttonReScan.Name = "buttonReScan";
            buttonReScan.Content = "Re-Scan";
            buttonReScan.ToolTip = "Re-Scan for new computers or bring existing computers back on-line";
            buttonReScan.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
            buttonReScan.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            buttonReScan.Width = 75;
            buttonReScan.Height = 23;
            Canvas.SetLeft(buttonReScan, 2);
            Canvas.SetTop(buttonReScan, 2);
            //Canvas.SetLeft(buttonReScan, (MerLANMainCanvas.Width - buttonReScan.Width) / 2);
            //Canvas.SetTop(buttonReScan, SensorGUI.MaxSensorsHeight + 10);
            buttonReScan.Click += buttonReScan_Click;
            MerLANMainCanvas.Children.Add(buttonReScan);

            // Drag Managers
            _dragHelperMerLANMainCanvas = new DragManager(MerLANMainCanvas,
                new IDataProvider[] {
                    _canvasTextBlockDataProvider,
                    _canvasDecadeVuMeterDataProvider,
                    _canvasDial180EastDataProvider,
                    _canvasDial180NorthDataProvider,
                    _canvasDial180SouthDataProvider,
                    _canvasDial180WestDataProvider,
                    _canvasDial360DataProvider,
                    _canvasDial90EastDataProvider,
                    _canvasDial90NorthDataProvider,
                    _canvasDial90NorthEastDataProvider,
                    _canvasDial90NorthWestDataProvider,
                    _canvasDial90SouthDataProvider,
                    _canvasDial90SouthEastDataProvider,
                    _canvasDial90SouthWestDataProvider,
                    _canvasDial90WestDataProvider,
                    _canvasOdometerDataProvider,
                    _canvasPlainThermometerDataProvider,
                    _canvasProgressBarDataProvider,
                    _canvasWallThermometerDataProvider
                });

            // Drop Managers
            _dropHelperMerLANMainCanvas = new DropManager(MerLANMainCanvas,
                new IDataConsumer[] {
                    _canvasTextBlockDataConsumer,
                    _canvasDecadeVuMeterDataConsumer,
                    _canvasDial180EastDataConsumer,
                    _canvasDial180NorthDataConsumer,
                    _canvasDial180SouthDataConsumer,
                    _canvasDial180WestDataConsumer,
                    _canvasDial360DataConsumer,
                    _canvasDial90EastDataConsumer,
                    _canvasDial90NorthDataConsumer,
                    _canvasDial90NorthEastDataConsumer,
                    _canvasDial90NorthWestDataConsumer,
                    _canvasDial90SouthDataConsumer,
                    _canvasDial90SouthEastDataConsumer,
                    _canvasDial90SouthWestDataConsumer,
                    _canvasDial90WestDataConsumer,
                    _canvasOdometerDataConsumer,
                    _canvasPlainThermometerDataConsumer,
                    _canvasProgressBarDataConsumer,
                    _canvasWallThermometerDataConsumer
                });

            _colorfulFirework.Start();
        }

    }

    public class ThreadComputerGUI
    {
        private ComputerGUI _computerGUI;

        internal ThreadComputerGUI(ComputerGUI computerGUI)
        {
            _computerGUI = computerGUI;
        }

        public Thread Thread { get; set; }
        public bool Stop { get; set; }

        private delegate void NoArgDelegate();

        public void Refreh()
        {

            try
            {
                string hardwareSensorData;
                string[] hardwareData;
                int hardwareIndex;
                string[] sensorData;
                int sensorIndex;
                string baseAddress;
                HttpWebRequest req;
                HttpWebResponse resp;

                while (!this.Stop)
                {

                    if (_computerGUI.Online && _computerGUI.Enabled)
                    {

                        try
                        {
                            baseAddress = "http://" + _computerGUI.IP + ":8715";
                            req = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/SensorData");
                            req.Method = "GET"; // "POST";
                            resp = (HttpWebResponse)req.GetResponse();
                            hardwareSensorData = (new StreamReader(resp.GetResponseStream())).ReadToEnd();
                            resp.Close();
                            //hardwareSensorData = _computerGUI.ComputerProxy.SensorData;
                            hardwareData = hardwareSensorData.Split('|');
                            hardwareIndex = 1;

                            _computerGUI.MerLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                        (NoArgDelegate)delegate
                                                        {
                                                            foreach (HardwareGUI hardwareGUI in _computerGUI.HardwareGUIs)
                                                            {
                                                                sensorData = hardwareData[hardwareIndex++].Split('~');
                                                                sensorIndex = 1;

                                                                if (_computerGUI.Online && hardwareGUI.Enabled)
                                                                {
                                                                    foreach (SensorGUI sensorGUI in hardwareGUI.SensorGUIs)
                                                                    {
                                                                        if (_computerGUI.Online && sensorGUI.Enabled)
                                                                        {
                                                                            //sensorGUI.Refresh();
                                                                            sensorGUI.Refresh(sensorData[sensorIndex++]);
                                                                            //Thread.Sleep(1);
                                                                        }

                                                                        if (this.Stop)
                                                                            break;

                                                                    }

                                                                    //Thread.Sleep(1);

                                                                }

                                                                if (this.Stop)
                                                                    break;

                                                            }

                                                            foreach (SoftwareGUI softwareGUI in _computerGUI.SoftwareGUIs)
                                                            {

                                                                if (_computerGUI.Online && softwareGUI.Enabled)
                                                                {
                                                                    req = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/PingGetAvg/" + softwareGUI.Name);
                                                                    req.Method = "GET"; // "POST";
                                                                    resp = (HttpWebResponse)req.GetResponse();
                                                                    softwareGUI.Value = (new StreamReader(resp.GetResponseStream())).ReadToEnd();
                                                                    resp.Close();
                                                                    //softwareGUI.Value = _computerGUI.ComputerProxy.PingGetAvg(softwareGUI.Name).ToString();
                                                                    //Thread.Sleep(1);
                                                                }

                                                                if (this.Stop)
                                                                    break;

                                                            }

                                                        });

                        }
                        catch (SocketException) { _computerGUI.Online = false; }
                        catch (RemotingException) { _computerGUI.Online = false; }
                        catch (ThreadInterruptedException) { }
                        catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }

                    }

                    if (!this.Stop)
                        Thread.Sleep(500);

                }

            }
            catch (ThreadInterruptedException) { }

        }

    }

}
