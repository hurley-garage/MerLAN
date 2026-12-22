using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using System.ComponentModel;

using System.Windows.Data;
using System.Globalization;

using System.Xml;
using System.Net.Sockets;
using System.Runtime.Remoting;

using HardwareMonitor;
using HardwareMonitor.Hardware;

using MerLANLib;
using System.Net;
using System.IO;

namespace MerLAN
{

    internal class ComputerGUI //: INotifyPropertyChanged
    {
        public static Brush BrushComputerEnabled = new SolidColorBrush(Colors.Khaki);
        public static Brush BrushComputerDisabled = new SolidColorBrush(Colors.LightGray);
        private static BooleanToForegroundConverter BooleanToForegroundConverter = new BooleanToForegroundConverter();
        private static BooleanToTooltipConverter BooleanToTooltipConverter = new BooleanToTooltipConverter();

        internal ComputerGUI(MerLANMain merLANMain, ComputerProxy computerProxy, string ip, string name, XmlNode xmlNodeComputer)
        {
            this.MerLANMain = merLANMain;
            this.MerLANMainCanvas = merLANMain.MerLANMainCanvas;
            this.IP = ip;
            this.XmlNodeComputer = xmlNodeComputer;

            XmlAttribute xmlAttribute = null;

            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["name"];

            if (xmlAttribute == null)
                this.Name = name.ToUpper();
            else
                this.Name = xmlAttribute.Value;

            this.ComputerProxy = computerProxy;
            //Computer computer = computerProxy.Computer;
            //this.Computer = computer;
            string baseAddress = "http://" + this.IP + ":8715";
            HttpWebRequest req = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/ComputerData");
            req.Method = "GET"; // "POST";
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
            string computerData = (new StreamReader(resp.GetResponseStream())).ReadToEnd();
            resp.Close();
            //string computerData = computerProxy.ComputerData;
            string[] computerHardwares = computerData.Split('|');
            string[] computerHardwareSensors;
            string computerHardwareData;
            string[] computerHardwareDataPieces;
            string hardwareIdentifier;
            string hardwareName;
            string hardwareType;

            HardwareGUI hardwareGUI;
            //HardwareGUI[] hardwareGUIs = new HardwareGUI[computer.Hardware.Length];
            HardwareGUI[] hardwareGUIs = new HardwareGUI[computerHardwares.Length - 1];
            int hardwareGUIIndex = 0;
            XmlNode xmlNodeHardware = null;
            string computerHardware;

            //foreach (IHardware hardware in computer.Hardware)
            for (int computerHardwareIndex = 1; computerHardwareIndex < computerHardwares.Length; computerHardwareIndex++)
            {
                computerHardware = computerHardwares[computerHardwareIndex];
                computerHardwareSensors = computerHardware.Split('~');
                computerHardwareData = computerHardwareSensors[0];
                computerHardwareDataPieces = computerHardwareData.Split('`');
                hardwareIdentifier = computerHardwareDataPieces[0];
                hardwareName = computerHardwareDataPieces[1];
                hardwareType = computerHardwareDataPieces[2];

                if (xmlNodeComputer != null)
                    //xmlNodeHardware = xmlNodeComputer.SelectSingleNode("Hardwares/Hardware[@identifier='" + hardware.Identifier.ToString() + "']");
                    xmlNodeHardware = xmlNodeComputer.SelectSingleNode("Hardwares/Hardware[@identifier='" + hardwareIdentifier + "']");

                //hardwareGUI = new HardwareGUI(this, hardware, xmlNodeHardware);
                hardwareGUI = new HardwareGUI(this, hardwareIdentifier, hardwareName, hardwareType, computerHardwareSensors, xmlNodeHardware);
                hardwareGUIs[hardwareGUIIndex++] = hardwareGUI;
            }

            this.HardwareGUIs = hardwareGUIs;

            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["enabled"];

            if (xmlAttribute == null)
                this.Enabled = true;
            else
                try { this.Enabled = System.Convert.ToBoolean(xmlAttribute.Value); } catch { this.Enabled = true; }

            this.SoftwareGUIs = new SoftwareGUI[0];

            if (xmlNodeComputer != null)
            {
                XmlNodeList xmlNodeSoftwares = xmlNodeComputer.SelectNodes("Softwares/Software");

                if (xmlNodeSoftwares != null && xmlNodeSoftwares.Count > 0)
                {
                    SoftwareGUI softwareGUI;
                    SoftwareGUI[] softwareGUIs = new SoftwareGUI[xmlNodeSoftwares.Count];
                    int softwareGUIIndex = 0;

                    foreach (XmlNode xmlNodeSoftware in xmlNodeSoftwares)
                    {
                        softwareGUI = new SoftwareGUI(this, xmlNodeSoftware);
                        softwareGUIs[softwareGUIIndex] = softwareGUI;

                        try
                        {
                            req = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/PingStart/" + softwareGUI.Name);
                            req.Method = "GET"; // "POST";
                            resp = (HttpWebResponse)req.GetResponse();
                            //(new StreamReader(resp.GetResponseStream())).ReadToEnd();
                            resp.Close();
                            //computerProxy.PingStart(softwareGUI.Name);
                        }
                        catch (SocketException) { }
                        catch (RemotingException) { }

                        softwareGUIIndex++;
                    }

                    this.SoftwareGUIs = softwareGUIs;
                }

            }

            this.Online = true;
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
            set { _enabled = value; } //OnPropertyChanged("Enabled"); } 
        }

        private bool _online;
        public bool Online
        {
            get { return _online; }

            set 
            {
                _online = value;

                if (this.TextBlock != null)
                    this.MerLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    this.TextBlock.Foreground = (Brush)ComputerGUI.BooleanToForegroundConverter.Convert(value, null, null, null);
                                                    this.TextBlock.ToolTip = (string)ComputerGUI.BooleanToTooltipConverter.Convert(value, null, null, null);
                                                });

            } //OnPropertyChanged("Online"); }

        }

        private ContextMenu CreateContextMenu(int computerTotIndex)
        {
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemCompDisable" + computerTotIndex.ToString();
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
            ComputerGUI computerGUI = (ComputerGUI)menuItem.Tag;

            switch (theHeader)
            {

                case "Disable":
                    ComputerGUI.Disable(computerGUI);
                    break;

            }

        }

        public static void Disable(ComputerGUI computerGUI)
        {

            foreach (HardwareGUI hardwareGUI in computerGUI.HardwareGUIs)
                HardwareGUI.Disable(hardwareGUI);

            Canvas merLANMainCanvas = computerGUI.MerLANMainCanvas;
            merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                        (NoArgDelegate)delegate
                                        {
                                            computerGUI.TextBlock.Visibility = Visibility.Hidden;
                                            computerGUI.TextBlock.DataContext = null;
                                            merLANMainCanvas.Children.Remove(computerGUI.TextBlock);
                                            computerGUI.TextBlock = null;
                                        });
            computerGUI.Enabled = false;
        }

        public void CreateTextBlock(int computerTotIndex, int hardwareTotIndex)
        {
            TextBlock textBlockComputer = new TextBlock();
            XmlNode xmlNodeComputer = this.XmlNodeComputer;
            XmlAttribute xmlAttribute = null;

            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["height"];

            if (xmlAttribute == null)
                textBlockComputer.Height = 23;
            else
                try { textBlockComputer.Height = System.Convert.ToDouble(xmlAttribute.Value); }
                catch { textBlockComputer.Height = 23; }

            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["width"];

            if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                try { textBlockComputer.Width = System.Convert.ToDouble(xmlAttribute.Value); }
                catch { }

            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["canvasleft"];

            if (xmlAttribute == null)
                Canvas.SetLeft(textBlockComputer, 10);
            else
                try { Canvas.SetLeft(textBlockComputer, System.Convert.ToDouble(xmlAttribute.Value)); }
                catch { Canvas.SetLeft(textBlockComputer, 10); }


            if (xmlNodeComputer != null)
                xmlAttribute = xmlNodeComputer.Attributes["canvastop"];

            if (xmlAttribute == null)
                Canvas.SetTop(textBlockComputer, 40 + (23 * computerTotIndex) + (23 * hardwareTotIndex) + (23 * hardwareTotIndex) + (50 * hardwareTotIndex));
            else
                try { Canvas.SetTop(textBlockComputer, System.Convert.ToDouble(xmlAttribute.Value)); }
                catch { Canvas.SetTop(textBlockComputer, 40 + (23 * computerTotIndex) + (23 * hardwareTotIndex) + (23 * hardwareTotIndex) + (50 * hardwareTotIndex)); }

            textBlockComputer.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            textBlockComputer.Name = "textBlockComp" + computerTotIndex.ToString();
            textBlockComputer.Text = this.Name;
            textBlockComputer.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            textBlockComputer.Foreground = ComputerGUI.BrushComputerEnabled;
            textBlockComputer.FontStyle = FontStyles.Oblique;
            textBlockComputer.FontWeight = FontWeights.Bold;
            textBlockComputer.FontSize = 17;
            textBlockComputer.ToolTip = this.Name + " on-line";
            textBlockComputer.ContextMenu = this.CreateContextMenu(computerTotIndex);
            //textBlockComputer.DataContext = this;
            //Binding binding = new Binding("Online");
            //binding.Converter = ComputerGUI.BooleanToForegroundConverter;
            //textBlockComputer.SetBinding(TextBlock.ForegroundProperty, binding);
            //binding = new Binding("Online");
            //binding.Converter = ComputerGUI.BooleanToTooltipConverter;
            //binding.ConverterParameter = this.Name;
            //textBlockComputer.SetBinding(TextBlock.ToolTipProperty, binding);
            this.TextBlock = textBlockComputer;
        }

        public MerLANMain MerLANMain { get; set; }
        public Canvas MerLANMainCanvas { get; set; }
        public ComputerProxy ComputerProxy { get; set; }
        //public Computer Computer { get; set; }
        public string IP { get; set; }
        public string Name { get; set; }
        public XmlNode XmlNodeComputer { get; set; }
        public TextBlock TextBlock { get; set; }
        public HardwareGUI[] HardwareGUIs { get; set; }
        public SoftwareGUI[] SoftwareGUIs { get; set; }
    }

    public class BooleanToForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is Boolean)
            {
                return ((bool)value) ? ComputerGUI.BrushComputerEnabled : ComputerGUI.BrushComputerDisabled;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BooleanToTooltipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is Boolean)
            {
                return (string)parameter + (((bool)value) ? " on-line" : " off-line");
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}
