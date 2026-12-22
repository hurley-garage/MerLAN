using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using System.ComponentModel;

using System.Xml;

namespace MerLAN
{

    internal class SoftwareGUI //: INotifyPropertyChanged
    {
        public enum SoftwareTypes
        {
            Ping = 0
        }

        private Brush _brushSoftware = new SolidColorBrush(Colors.LightSeaGreen);

        internal SoftwareGUI(ComputerGUI computerGUI, XmlNode xmlNodeSoftware)
        {
            this.ComputerGUI = computerGUI;
            this.XmlNodeSoftware = xmlNodeSoftware;
            XmlAttribute xmlAttribute = null;
            xmlAttribute = xmlNodeSoftware.Attributes["identifier"];

            if (xmlAttribute != null)
                this.Identifier = xmlAttribute.Value;
            else
                this.Identifier = System.Guid.NewGuid().ToString();

            xmlAttribute = xmlNodeSoftware.Attributes["name"];

            if (xmlAttribute != null)
                this.Name = xmlAttribute.Value;

            xmlAttribute = xmlNodeSoftware.Attributes["type"];

            if (xmlAttribute != null)
            {
                SoftwareTypes softwareType;
                try { if (Enum.TryParse<SoftwareTypes>((string)xmlAttribute.Value, out softwareType)) this.SoftwareType = softwareType; else this.SoftwareType = SoftwareTypes.Ping; }
                catch { this.SoftwareType = SoftwareTypes.Ping; }
            }
            else
                this.SoftwareType = SoftwareTypes.Ping;

            xmlAttribute = xmlNodeSoftware.Attributes["enabled"];

            if (xmlAttribute != null)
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
            set { _enabled = value; } // OnPropertyChanged("Enabled"); }
        }

        private string _value;
        public string Value
        {
            get { return _value; }

            set 
            { 
                _value = value;
                //this.ComputerGUI.MerLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                //                            (NoArgDelegate)delegate
                //                            {
                                                this.TextBlock.Text = value;
                //                            });
            } // OnPropertyChanged("Value"); }

        }

        private ContextMenu CreateContextMenu(int hardwareTotIndex)
        {
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemSWDisable" + hardwareTotIndex.ToString();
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
            SoftwareGUI hardwareGUI = (SoftwareGUI)menuItem.Tag;

            switch (theHeader)
            {

                case "Disable":
                    SoftwareGUI.Disable(hardwareGUI);
                    break;

            }

        }

        public static void Disable(SoftwareGUI softwareGUI)
        {
            Canvas merLANMainCanvas = softwareGUI.ComputerGUI.MerLANMainCanvas;
            merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                        (NoArgDelegate)delegate
                                        {
                                            softwareGUI.TextBlock.Visibility = Visibility.Hidden;
                                            softwareGUI.TextBlock.DataContext = null;
                                            merLANMainCanvas.Children.Remove(softwareGUI.TextBlock);
                                            softwareGUI.TextBlock = null;
                                        });
            softwareGUI.Enabled = false;
        }

        public void CreateTextBlock(int computerTotIndex, int softwareTotIndex)
        {
            TextBlock textBlockSoftware = new TextBlock();
            XmlNode xmlNodeSoftware = this.XmlNodeSoftware;
            XmlAttribute xmlAttribute = null;

            if (xmlNodeSoftware != null)
                xmlAttribute = xmlNodeSoftware.Attributes["height"];

            if (xmlAttribute == null)
                textBlockSoftware.Height = 23;
            else
                try { textBlockSoftware.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { textBlockSoftware.Height = 23; }

            if (xmlNodeSoftware != null)
                xmlAttribute = xmlNodeSoftware.Attributes["width"];

            if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                try { textBlockSoftware.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { }

            if (xmlNodeSoftware != null)
                xmlAttribute = xmlNodeSoftware.Attributes["canvasleft"];

            if (xmlAttribute == null)
                Canvas.SetLeft(textBlockSoftware, 10);
            else
                try { Canvas.SetLeft(textBlockSoftware, System.Convert.ToDouble(xmlAttribute.Value)); } catch { Canvas.SetLeft(textBlockSoftware, 10); }


            if (xmlNodeSoftware != null)
                xmlAttribute = xmlNodeSoftware.Attributes["canvastop"];

            if (xmlAttribute == null)
                Canvas.SetTop(textBlockSoftware, 40 + (23 * (computerTotIndex + 1)) + (23 * softwareTotIndex) + (23 * softwareTotIndex) + (50 * softwareTotIndex));
            else
                try { Canvas.SetTop(textBlockSoftware, System.Convert.ToDouble(xmlAttribute.Value)); } catch { Canvas.SetTop(textBlockSoftware, 40 + (23 * (computerTotIndex + 1)) + (23 * softwareTotIndex) + (23 * softwareTotIndex) + (50 * softwareTotIndex)); }

            textBlockSoftware.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            textBlockSoftware.Name = "textBlockSW" + softwareTotIndex.ToString();
            textBlockSoftware.Text = this.Name;
            textBlockSoftware.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            textBlockSoftware.Foreground = _brushSoftware;
            textBlockSoftware.FontStyle = FontStyles.Italic;
            textBlockSoftware.FontWeight = FontWeights.Bold;
            textBlockSoftware.FontSize = 17;
            textBlockSoftware.ToolTip = ComputerGUI.Name + "." + this.Name + " " + this.SoftwareType.ToString();
            textBlockSoftware.ContextMenu = this.CreateContextMenu(softwareTotIndex);
            //textBlockSoftware.DataContext = this;
            //textBlockSoftware.SetBinding(TextBlock.TextProperty, "Value");
            this.TextBlock = textBlockSoftware;
        }

        internal ComputerGUI ComputerGUI { get; set; }
        public TextBlock TextBlock { get; set; }
        public SoftwareTypes SoftwareType { get; set; }
        public XmlNode XmlNodeSoftware { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
    }

}
