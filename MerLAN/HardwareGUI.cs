using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using System.ComponentModel;

using System.Xml;

using HardwareMonitor.Hardware;

using MerLANLib;

namespace MerLAN
{

    internal class HardwareGUI //: INotifyPropertyChanged
    {
        private Brush _brushHardware = new SolidColorBrush(Colors.LightSeaGreen);

        //internal HardwareGUI(ComputerGUI computerGUI, IHardware hardware, XmlNode xmlNodeHardware)
        internal HardwareGUI(ComputerGUI computerGUI, string hardwareIdentifier, string hardwareName, string hardwareTypeString, string[] computerHardwareSensors, XmlNode xmlNodeHardware)
        {
            this.ComputerGUI = computerGUI;
            //this.Hardware = hardware;
            this.XmlNodeHardware = xmlNodeHardware;
            //this.HardwareType = hardware.HardwareType;
            HardwareType hardwareType;
            Enum.TryParse<HardwareType>(hardwareTypeString, out hardwareType);
            this.HardwareType = hardwareType;
            this.HardwareTypeString = hardwareTypeString;
            //this.Identifier = hardware.Identifier.ToString();
            this.Identifier = hardwareIdentifier;

            XmlAttribute xmlAttribute = null;

            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["name"];

            if (xmlAttribute == null)
                //this.Name = hardware.Name;
                this.Name = hardwareName;
            else
                this.Name = xmlAttribute.Value;

            //SensorGUI[] sensorGUIs = new SensorGUI[hardware.Sensors.Length];
            SensorGUI[] sensorGUIs = new SensorGUI[computerHardwareSensors.Length - 1];
            SensorGUI sensorGUI;
            int sensorGUIIndex = 0;
            XmlNode xmlNodeSensor = null;
            string computerHardwareSensorData;
            string[] computerHardwareSensorPieces;
            string sensorIdentifier;
            string sensorName;
            string sensorType;

            //foreach (ISensor sensor in hardware.Sensors)
            for (int computerHardwareSensorIndex = 1; computerHardwareSensorIndex < computerHardwareSensors.Length; computerHardwareSensorIndex++)
            {
                computerHardwareSensorData = computerHardwareSensors[computerHardwareSensorIndex];
                computerHardwareSensorPieces = computerHardwareSensorData.Split('`');
                sensorIdentifier = computerHardwareSensorPieces[0];
                sensorName = computerHardwareSensorPieces[1];
                sensorType = computerHardwareSensorPieces[2];

                if (xmlNodeHardware != null)
                    //xmlNodeSensor = xmlNodeHardware.SelectSingleNode("Sensors/Sensor[@identifier='" + sensor.Identifier.ToString() + "']");
                    xmlNodeSensor = xmlNodeHardware.SelectSingleNode("Sensors/Sensor[@identifier='" + sensorIdentifier + "']");

                //sensorGUI = new SensorGUI(this, sensor, xmlNodeSensor);
                sensorGUI = new SensorGUI(this, sensorIdentifier, sensorName, sensorType, xmlNodeSensor);
                sensorGUIs[sensorGUIIndex++] = sensorGUI;
            }

            //if (hardware.HardwareType != HardwareType.Mainboard)
            //    this.Enabled = true;

            this.SensorGUIs = sensorGUIs;

            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["enabled"];

            if (xmlAttribute == null)
                this.Enabled = true;
            else
                try { this.Enabled = System.Convert.ToBoolean(xmlAttribute.Value); } catch { this.Enabled = true; }

        }

        //public event PropertyChangedEventHandler PropertyChanged;

        //protected void OnPropertyChanged(string propertyName)
        //{
        //    if (this.PropertyChanged != null)
        //        this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        //}

        private bool _enabled;
        public bool Enabled
        {
            get { return _enabled; }
            set { _enabled = value; } 
        } //OnPropertyChanged("Enabled"); } }

        private ContextMenu CreateContextMenu(int hardwareTotIndex)
        {
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemHWDisable" + hardwareTotIndex.ToString();
            menuItem.Header = "Disable";
            menuItem.Click += MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            return contextMenu;
        }

        private delegate void NoArgDelegate();

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = (MenuItem)e.OriginalSource;
            string theHeader = menuItem.Header.ToString();
            HardwareGUI hardwareGUI = (HardwareGUI)menuItem.Tag;

            switch (theHeader)
            {

                case "Disable":
                    HardwareGUI.Disable(hardwareGUI);
                    break;

            }

        }

        public static void Disable(HardwareGUI hardwareGUI)
        {

            foreach (SensorGUI sensorGUI in hardwareGUI.SensorGUIs)
                SensorGUI.Disable(sensorGUI);

            Canvas merLANMainCanvas = hardwareGUI.ComputerGUI.MerLANMainCanvas;
            merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                        (NoArgDelegate)delegate
                                        {
                                            hardwareGUI.TextBlock.Visibility = Visibility.Hidden;
                                            hardwareGUI.TextBlock.DataContext = null;
                                            merLANMainCanvas.Children.Remove(hardwareGUI.TextBlock);
                                            hardwareGUI.TextBlock = null;
                                        });
            hardwareGUI.Enabled = false;
        }

        public void CreateTextBlock(int computerTotIndex, int hardwareTotIndex)
        {
            //IHardware hardware = this.Hardware;
            TextBlock textBlockHardware = new TextBlock();
            XmlNode xmlNodeHardware = this.XmlNodeHardware;
            XmlAttribute xmlAttribute = null;

            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["height"];

            if (xmlAttribute == null)
                textBlockHardware.Height = 23;
            else
                try { textBlockHardware.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { textBlockHardware.Height = 23; }

            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["width"];

            if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                try { textBlockHardware.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { }

            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["canvasleft"];

            if (xmlAttribute == null)
                Canvas.SetLeft(textBlockHardware, 10);
            else
                try { Canvas.SetLeft(textBlockHardware, System.Convert.ToDouble(xmlAttribute.Value)); } catch { Canvas.SetLeft(textBlockHardware, 10); }


            if (xmlNodeHardware != null)
                xmlAttribute = xmlNodeHardware.Attributes["canvastop"];

            if (xmlAttribute == null)
                Canvas.SetTop(textBlockHardware, 40 + (23 * (computerTotIndex + 1)) + (23 * hardwareTotIndex) + (23 * hardwareTotIndex) + (50 * hardwareTotIndex));
            else
                try { Canvas.SetTop(textBlockHardware, System.Convert.ToDouble(xmlAttribute.Value)); } catch { Canvas.SetTop(textBlockHardware, 40 + (23 * (computerTotIndex + 1)) + (23 * hardwareTotIndex) + (23 * hardwareTotIndex) + (50 * hardwareTotIndex)); }

            textBlockHardware.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            textBlockHardware.Name = "textBlockHW" + hardwareTotIndex.ToString();
            textBlockHardware.Text = this.Name;
            textBlockHardware.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            textBlockHardware.Foreground = _brushHardware;
            textBlockHardware.FontStyle = FontStyles.Italic;
            textBlockHardware.FontWeight = FontWeights.Bold;
            textBlockHardware.FontSize = 17;
            //textBlockHardware.ToolTip = ComputerGUI.Name + "." + this.Name + " " + this.HardwareType.ToString();
            textBlockHardware.ToolTip = ComputerGUI.Name + "." + this.Name + " " + this.HardwareTypeString;
            textBlockHardware.ContextMenu = this.CreateContextMenu(hardwareTotIndex);
            this.TextBlock = textBlockHardware;
        }

        internal ComputerGUI ComputerGUI { get; set; }
        //public IHardware Hardware { get; set; }
        public TextBlock TextBlock { get; set; }
        public SensorGUI[] SensorGUIs { get; set; }
        public HardwareType HardwareType { get; set; }
        public string HardwareTypeString { get; set; }
        public XmlNode XmlNodeHardware { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
    }

}
