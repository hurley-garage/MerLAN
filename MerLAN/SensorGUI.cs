using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using System.Windows.Data;
using System.Globalization;

using System.Xml;

using HardwareMonitor.Hardware;

using MerLANLib;

using MerLANLib.Dashboarding;

namespace MerLAN
{

    internal class SensorGUI //: INotifyPropertyChanged
    {
        public static Brush BrushSensorProgressBarNormal = new SolidColorBrush(Colors.DarkGreen);
        public static Brush BrushSensorNormal = new SolidColorBrush(Colors.LightBlue);
        public static Brush BrushSensorProgressBarCaution = new SolidColorBrush(Colors.DarkOrange);
        public static Brush BrushSensorCaution = new SolidColorBrush(Colors.Orange);
        public static Brush BrushSensorProgressBarAlert = new SolidColorBrush(Colors.DarkRed);
        public static Brush BrushSensorAlert = new SolidColorBrush(Colors.Red);

        public static ColorPointCollection ColorPointCollectionNormalNone;
        public static ColorPointCollection ColorPointCollectionNormalBlue;
        public static ColorPointCollection ColorPointCollectionCaution;
        public static ColorPointCollection ColorPointCollectionAlert;

        private static Color DialFaceTextColor = Colors.White;
        private static Color DialValueTextColor = Colors.Black;

        private static TextBlockTempValueToForegroundConverter TextBlockTempValueToForegroundConverter = new TextBlockTempValueToForegroundConverter();
        private static ProgressBarTempValueToForegroundConverter ProgressBarTempValueToForegroundConverter = new ProgressBarTempValueToForegroundConverter();
        private static DialTempValueToNeedleColorRange DialTempValueToNeedleColorRange = new DialTempValueToNeedleColorRange();
        private static DialTempValueToFaceColor DialTempValueToFaceColor = new DialTempValueToFaceColor();
        private static ThermometerTempValueToMecuryColorRange ThermometerTempValueToMecuryColorRange = new ThermometerTempValueToMecuryColorRange();
        private static ValueToValueRound ValueToValueRound = new ValueToValueRound();

        //internal SensorGUI(HardwareGUI hardwareGUI, ISensor sensor, XmlNode xmlNodeSensor)
        internal SensorGUI(HardwareGUI hardwareGUI, string sensorIdentifier, string sensorName, string sensorTypeString, XmlNode xmlNodeSensor)
        {
            this.HardwareGUI = hardwareGUI;
            //this.Sensor = sensor;
            this.XmlNodeSensor = xmlNodeSensor;
            this.MerLANMainCanvas = hardwareGUI.ComputerGUI.MerLANMain.MerLANMainCanvas;
            //this.Identifier = sensor.Identifier.ToString();
            this.Identifier = sensorIdentifier;

            XmlAttribute xmlAttribute = null;

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["name"];

            if (xmlAttribute == null)
                //this.Name = sensor.Name;
                this.Name = sensorName;
            else
                this.Name = xmlAttribute.Value;

            //this.SensorType = sensor.SensorType;
            SensorType sensorType;
            Enum.TryParse<SensorType>(sensorTypeString, out sensorType);
            this.SensorType = sensorType;
            this.SensorTypeString = sensorTypeString;

            //if (sensor.SensorType == SensorType.Load || sensor.SensorType == SensorType.Temperature)
            //    this.Enabled = true;

            if (ColorPointCollectionNormalNone == null)
            {
                ColorPoint colorPoint;
                ColorPointCollectionNormalNone = new ColorPointCollection();

                ColorPointCollectionNormalBlue = new ColorPointCollection();
                colorPoint = new ColorPoint();
                colorPoint.HiColor = Colors.Blue;
                colorPoint.LowColor = Colors.Blue;
                ColorPointCollectionNormalBlue.Add(colorPoint);

                ColorPointCollectionCaution = new ColorPointCollection();
                colorPoint = new ColorPoint();
                colorPoint.HiColor = Colors.Orange;
                colorPoint.LowColor = Colors.Orange;
                ColorPointCollectionCaution.Add(colorPoint);

                ColorPointCollectionAlert = new ColorPointCollection();
                colorPoint = new ColorPoint();
                colorPoint.HiColor = Colors.Red;
                colorPoint.LowColor = Colors.Red;
                ColorPointCollectionAlert.Add(colorPoint);
            }

            //Refresh();

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["enabled"];

            if (xmlAttribute == null)
                this.Enabled = true;
            else
                try { this.Enabled = System.Convert.ToBoolean(xmlAttribute.Value); }
                catch { this.Enabled = true; }

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["textbox.hidden"];

            if (xmlAttribute == null)
                this.TextboxHidden = false;
            else
                try { this.TextboxHidden = System.Convert.ToBoolean(xmlAttribute.Value); }
                catch { this.TextboxHidden = false; }

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["sensor.hidden"];

            if (xmlAttribute == null)
                this.SensorHidden = false;
            else
                try { this.SensorHidden = System.Convert.ToBoolean(xmlAttribute.Value); }
                catch { this.SensorHidden = false; }

        }

        //public event PropertyChangedEventHandler PropertyChanged;

        //protected void OnPropertyChanged(string propertyName)
        //{
        //    if (this.PropertyChanged != null)
        //        this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        //}

        private ContextMenu CreateContextMenuTextBox(int sensorTotIndex)
        {
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemTextBoxHide" + sensorTotIndex.ToString();
            menuItem.Header = "Hide Text";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            contextMenu.Items.Add(new Separator());
            menuItem = new MenuItem();
            menuItem.Name = "menuItemTextBoxUnhideSensor" + sensorTotIndex.ToString();
            menuItem.Header = "Un-hide Sensor";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            return contextMenu;
        }

        private ContextMenu CreateContextMenuSensor(int sensorTotIndex)
        {
            ContextMenu contextMenu = new ContextMenu();
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemDecadeVuMeter" + sensorTotIndex.ToString();
            menuItem.Header = "DecadeVuMeter";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            MenuItem menuItemDials = new MenuItem();
            menuItemDials.Name = "menuItemDials" + sensorTotIndex.ToString();
            menuItemDials.Header = "Dials";
            contextMenu.Items.Add(menuItemDials);
            menuItemDials.Items.Add(CreateMenuSensorDial180s(sensorTotIndex));
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial360" + sensorTotIndex.ToString();
            menuItem.Header = "360";
            menuItem.Click += SensorGUI.MenuItemDials_Click;
            menuItem.Tag = this;
            menuItemDials.Items.Add(menuItem);
            menuItemDials.Items.Add(CreateMenuSensorDial90s(sensorTotIndex));
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorOdometer" + sensorTotIndex.ToString();
            menuItem.Header = "Odometer";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorPlainThermometer" + sensorTotIndex.ToString();
            menuItem.Header = "PlainThermometer";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorProgressBar" + sensorTotIndex.ToString();
            menuItem.Header = "ProgressBar";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorWallThermometer" + sensorTotIndex.ToString();
            menuItem.Header = "WallThermometer";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            contextMenu.Items.Add(new Separator());
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorHide" + sensorTotIndex.ToString();
            menuItem.Header = "Hide Sensor";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            contextMenu.Items.Add(new Separator());
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorUnhideText" + sensorTotIndex.ToString();
            menuItem.Header = "Un-hide Text";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            contextMenu.Items.Add(new Separator());
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDisable" + sensorTotIndex.ToString();
            menuItem.Header = "Disable";
            menuItem.Click += SensorGUI.MenuItem_Click;
            menuItem.Tag = this;
            contextMenu.Items.Add(menuItem);
            return contextMenu;
        }
        private MenuItem CreateMenuSensorDial180s(int sensorTotIndex)
        {
            MenuItem menuItemDial180s = new MenuItem();
            menuItemDial180s.Name = "menuItemDial180s" + sensorTotIndex.ToString();
            menuItemDial180s.Header = "180s";
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemDial180East" + sensorTotIndex.ToString();
            menuItem.Header = "East";
            menuItem.Click += SensorGUI.MenuItemDial180s_Click;
            menuItem.Tag = this;
            menuItemDial180s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemDial180North" + sensorTotIndex.ToString();
            menuItem.Header = "North";
            menuItem.Click += SensorGUI.MenuItemDial180s_Click;
            menuItem.Tag = this;
            menuItemDial180s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemDial180South" + sensorTotIndex.ToString();
            menuItem.Header = "South";
            menuItem.Click += SensorGUI.MenuItemDial180s_Click;
            menuItem.Tag = this;
            menuItemDial180s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial180West" + sensorTotIndex.ToString();
            menuItem.Header = "West";
            menuItem.Click += SensorGUI.MenuItemDial180s_Click;
            menuItem.Tag = this;
            menuItemDial180s.Items.Add(menuItem);
            return menuItemDial180s;
        }
        private MenuItem CreateMenuSensorDial90s(int sensorTotIndex)
        {
            MenuItem menuItemDial90s = new MenuItem();
            menuItemDial90s.Name = "menuItemDial90s" + sensorTotIndex.ToString();
            menuItemDial90s.Header = "90s";
            MenuItem menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90East" + sensorTotIndex.ToString();
            menuItem.Header = "East";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90North" + sensorTotIndex.ToString();
            menuItem.Header = "North";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90NorthEast" + sensorTotIndex.ToString();
            menuItem.Header = "NorthEast";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90NorthWest" + sensorTotIndex.ToString();
            menuItem.Header = "NorthWest";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90South" + sensorTotIndex.ToString();
            menuItem.Header = "South";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90SouthEast" + sensorTotIndex.ToString();
            menuItem.Header = "SouthEast";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90SouthWest" + sensorTotIndex.ToString();
            menuItem.Header = "SouthWest";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            menuItem = new MenuItem();
            menuItem.Name = "menuItemSensorDial90West" + sensorTotIndex.ToString();
            menuItem.Header = "West";
            menuItem.Click += SensorGUI.MenuItemDial90s_Click;
            menuItem.Tag = this;
            menuItemDial90s.Items.Add(menuItem);
            return menuItemDial90s;
        }

        private delegate void NoArgDelegate();

        private static void MenuItemDials_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = (MenuItem)e.OriginalSource;
            string theHeader = menuItem.Header.ToString();
            SensorGUI sensorGUI = (SensorGUI)menuItem.Tag;
            Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;

            switch (theHeader)
            {

                case "360":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial360);
                                                });
                    break;

            }

        }

        private static void MenuItemDial180s_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = (MenuItem)e.OriginalSource;
            string theHeader = menuItem.Header.ToString();
            SensorGUI sensorGUI = (SensorGUI)menuItem.Tag;
            Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;

            switch (theHeader)
            {

                case "East":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial180East);
                                                });
                    break;

                case "North":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial180North);
                                                });
                    break;

                case "South":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial180South);
                                                });
                    break;

                case "West":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial180West);
                                                });
                    break;

            }

        }

        private static void MenuItemDial90s_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = (MenuItem)e.OriginalSource;
            string theHeader = menuItem.Header.ToString();
            SensorGUI sensorGUI = (SensorGUI)menuItem.Tag;
            Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;

            switch (theHeader)
            {

                case "East":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90East);
                                                });
                    break;

                case "North":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90North);
                                                });
                    break;

                case "NorthEast":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90NorthEast);
                                                });
                    break;

                case "NorthWest":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90NorthWest);
                                                });
                    break;

                case "South":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90South);
                                                });
                    break;

                case "SouthEast":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90SouthEast);
                                                });
                    break;

                case "SouthWest":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90SouthWest);
                                                });
                    break;

                case "West":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Dial90West);
                                                });
                    break;

            }

        }

        private static void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuItem = (MenuItem)e.OriginalSource;
            string theHeader = menuItem.Header.ToString();
            SensorGUI sensorGUI = (SensorGUI)menuItem.Tag;
            Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;

            switch (theHeader)
            {

                case "Un-hide Sensor":

                    if (sensorGUI.VisualSensor == null)
                    {
                        merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                    (NoArgDelegate)delegate
                                                    {
                                                        SensorGUI.ControlShow(sensorGUI, sensorGUI.ProgressBar);
                                                        sensorGUI.SensorHidden = false;
                                                    });
                    }

                    break;

                case "Un-hide Text":

                    if (sensorGUI.TextBlock == null)
                    {
                        merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                    (NoArgDelegate)delegate
                                                    {
                                                        sensorGUI.CreateTextBlock();
                                                        merLANMainCanvas.Children.Add(sensorGUI.TextBlock);
                                                        sensorGUI.TextboxHidden = false;
                                                    });
                    }

                    break;

                case "Hide Text":
                    
                    if (sensorGUI.TextBlock != null)
                    {
                        merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                    (NoArgDelegate)delegate
                                                    {
                                                        SensorGUI.ControlHide(sensorGUI, sensorGUI.TextBlock);
                                                        sensorGUI.TextBlock = null;
                                                        sensorGUI.TextboxHidden = true;
                                                    });
                    }

                    break;

                case "Hide Sensor":

                    if (sensorGUI.VisualSensor != null)
                    {
                        merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                    (NoArgDelegate)delegate
                                                    {
                                                        SensorGUI.ControlHide(sensorGUI, sensorGUI.VisualSensor);
                                                        sensorGUI.VisualSensor = null;
                                                        sensorGUI._decadeVuMeter = null;
                                                        sensorGUI._dial180East = null;
                                                        sensorGUI._dial180North = null;
                                                        sensorGUI._dial180South = null;
                                                        sensorGUI._dial180West = null;
                                                        sensorGUI._dial360 = null;
                                                        sensorGUI._dial90East = null;
                                                        sensorGUI._dial90North = null;
                                                        sensorGUI._dial90NorthEast = null;
                                                        sensorGUI._dial90NorthWest = null;
                                                        sensorGUI._dial90South = null;
                                                        sensorGUI._dial90SouthEast = null;
                                                        sensorGUI._dial90SouthWest = null;
                                                        sensorGUI._dial90West = null;
                                                        sensorGUI._odometer = null;
                                                        sensorGUI._plainThermometer = null;
                                                        sensorGUI._progressBar = null;
                                                        sensorGUI._wallThermometer = null;
                                                        sensorGUI.SensorHidden = true;
                                                    });
                    }

                    break;

                case "Disable":
                    SensorGUI.Disable(sensorGUI);
                    break;

                case "DecadeVuMeter":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.DecadeVuMeter);
                                                });
                    break;

                case "Odometer":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.Odometer);
                                                });
                    break;

                case "PlainThermometer":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._progressBar = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.PlainThermometer);
                                                });
                    break;

                case "ProgressBar":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._wallThermometer);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._wallThermometer = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.ProgressBar);
                                                });
                    break;

                case "WallThermometer":
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._decadeVuMeter);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial180West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial360);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90East);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90North);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90NorthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90South);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthEast);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90SouthWest);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._dial90West);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._odometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._plainThermometer);
                                                    SensorGUI.ControlHide(sensorGUI, sensorGUI._progressBar);
                                                    sensorGUI._decadeVuMeter = null;
                                                    sensorGUI._dial180East = null;
                                                    sensorGUI._dial180North = null;
                                                    sensorGUI._dial180South = null;
                                                    sensorGUI._dial180West = null;
                                                    sensorGUI._dial360 = null;
                                                    sensorGUI._dial90East = null;
                                                    sensorGUI._dial90North = null;
                                                    sensorGUI._dial90NorthEast = null;
                                                    sensorGUI._dial90NorthWest = null;
                                                    sensorGUI._dial90South = null;
                                                    sensorGUI._dial90SouthEast = null;
                                                    sensorGUI._dial90SouthWest = null;
                                                    sensorGUI._dial90West = null;
                                                    sensorGUI._odometer = null;
                                                    sensorGUI._plainThermometer = null;
                                                    sensorGUI._progressBar = null;
                                                    SensorGUI.ControlShow(sensorGUI, sensorGUI.WallThermometer);
                                                });
                    break;

            }

        }

        public static void Disable(SensorGUI sensorGUI)
        {
            Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;
            merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                        (NoArgDelegate)delegate
                                        {
                                            sensorGUI.TextBlock.Visibility = Visibility.Hidden;
                                            sensorGUI.TextBlock.DataContext = null;
                                            merLANMainCanvas.Children.Remove(sensorGUI.TextBlock);
                                            sensorGUI.TextBlock = null;
                                            sensorGUI.VisualSensor.Visibility = Visibility.Hidden;
                                            sensorGUI.VisualSensor.DataContext = null;
                                            merLANMainCanvas.Children.Remove(sensorGUI.VisualSensor);
                                            sensorGUI.VisualSensor = null;
                                            sensorGUI._decadeVuMeter = null;
                                            sensorGUI._dial180East = null;
                                            sensorGUI._dial180North = null;
                                            sensorGUI._dial180South = null;
                                            sensorGUI._dial180West = null;
                                            sensorGUI._dial360 = null;
                                            sensorGUI._dial90East = null;
                                            sensorGUI._dial90North = null;
                                            sensorGUI._dial90NorthEast = null;
                                            sensorGUI._dial90NorthWest = null;
                                            sensorGUI._dial90South = null;
                                            sensorGUI._dial90SouthEast = null;
                                            sensorGUI._dial90SouthWest = null;
                                            sensorGUI._dial90West = null;
                                            sensorGUI._odometer = null;
                                            sensorGUI._plainThermometer = null;
                                            sensorGUI._progressBar = null;
                                            sensorGUI._wallThermometer = null;
                                        });
            sensorGUI.Enabled = false;
        }

        private static void ControlHide(SensorGUI sensorGUI, FrameworkElement control)
        {

            if (control != null)
            {
                Canvas merLANMainCanvas = sensorGUI.HardwareGUI.ComputerGUI.MerLANMainCanvas;
                merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                            (NoArgDelegate)delegate
                                            {
                                                control.Visibility = Visibility.Hidden;
                                                control.DataContext = null;
                                                merLANMainCanvas.Children.Remove(control);
                                            });
            }

        }

        private static void ControlShow(SensorGUI sensorGUI, FrameworkElement control)
        {
            sensorGUI.VisualSensor = control;
        }

        public void CreateSensor(int computerTotIndex, int hardwareTotIndex, int sensorTotIndex, int sensorIndex)
        {
            Canvas merLANMainCanvas = this.MerLANMainCanvas;
            this.ComputerTotIndex = computerTotIndex;
            this.HardwareTotIndex = hardwareTotIndex;
            this.SensorTotIndex = sensorTotIndex;
            this.SensorIndex = sensorIndex;

            if (!(this.TextboxHidden))
            {
                this.CreateTextBlock();
                merLANMainCanvas.Children.Add(this.TextBlock);
            }

            if (!(this.SensorHidden))
            {
                XmlNode xmlNodeSensor = this.XmlNodeSensor;
                XmlAttribute xmlAttribute = null;

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["visualsensortype"];

                if (xmlAttribute == null)
                    this.VisualSensor = this.ProgressBar;
                else
                    switch (xmlAttribute.Value.ToLower())
                    {

                        case "merlanlib.dashboarding.decadevumeter":
                            this.VisualSensor = this.DecadeVuMeter;
                            break;

                        case "merlanlib.dashboarding.dial180east":
                            this.VisualSensor = this.Dial180East;
                            break;

                        case "merlanlib.dashboarding.dial180north":
                            this.VisualSensor = this.Dial180North;
                            break;

                        case "merlanlib.dashboarding.dial180south":
                            this.VisualSensor = this.Dial180South;
                            break;

                        case "merlanlib.dashboarding.dial180west":
                            this.VisualSensor = this.Dial180West;
                            break;

                        case "merlanlib.dashboarding.dial360":
                            this.VisualSensor = this.Dial360;
                            break;

                        case "merlanlib.dashboarding.dial90east":
                            this.VisualSensor = this.Dial90East;
                            break;

                        case "merlanlib.dashboarding.dial90north":
                            this.VisualSensor = this.Dial90North;
                            break;

                        case "merlanlib.dashboarding.dial90northeast":
                            this.VisualSensor = this.Dial90NorthEast;
                            break;

                        case "merlanlib.dashboarding.dial90northwest":
                            this.VisualSensor = this.Dial90NorthWest;
                            break;

                        case "merlanlib.dashboarding.dial90south":
                            this.VisualSensor = this.Dial90South;
                            break;

                        case "merlanlib.dashboarding.dial90southeast":
                            this.VisualSensor = this.Dial90SouthEast;
                            break;

                        case "merlanlib.dashboarding.dial90southwest":
                            this.VisualSensor = this.Dial90SouthWest;
                            break;

                        case "merlanlib.dashboarding.dial90west":
                            this.VisualSensor = this.Dial90West;
                            break;

                        case "merlanlib.dashboarding.odometer":
                            this.VisualSensor = this.Odometer;
                            break;

                        case "merlanlib.dashboarding.plainthermometer":
                            this.VisualSensor = this.PlainThermometer;
                            break;

                        case "system.windows.controls.progressbar":
                            this.VisualSensor = this.ProgressBar;
                            break;

                        case "merlanlib.dashboarding.wallthermometer":
                            this.VisualSensor = this.WallThermometer;
                            break;

                        default:
                            this.VisualSensor = this.ProgressBar;
                            break;
                    }

            }

        }

        public void CreateTextBlock()
        {
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;  
            TextBlock textBlockSensor = new TextBlock();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["tb.height"];

            if (xmlAttribute == null)
                textBlockSensor.Height = 23;
            else
                try { textBlockSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { textBlockSensor.Height = 23; }

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["tb.width"];

            if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                try { textBlockSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { }

            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["tb.canvasleft"];

            canvasLeft = 10 + (160 * sensorIndex);

            if (xmlAttribute == null)
            {
                Canvas.SetLeft(textBlockSensor, canvasLeft);

                if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                    SensorGUI.MaxSensorsWidth = canvasLeft + 160;

            }
            else
                try 
                {
                    canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                    Canvas.SetLeft(textBlockSensor, canvasLeftAttribute);

                    if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                }
                catch 
                {
                    Canvas.SetLeft(textBlockSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }


            if (xmlNodeSensor != null)
                xmlAttribute = xmlNodeSensor.Attributes["tb.canvastop"];

            canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * hardwareTotIndex) + (50 * hardwareTotIndex);

            if (xmlAttribute == null)
            {
                Canvas.SetTop(textBlockSensor, canvasTop);

                if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                    SensorGUI.MaxSensorsHeight = canvasTop + 50;

            }
            else
                try 
                {
                    canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                    Canvas.SetTop(textBlockSensor, canvasTopAttribute);

                    if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                        SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                } 
                catch 
                { 
                    Canvas.SetTop(textBlockSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }

            textBlockSensor.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            textBlockSensor.Name = "textBlockSensor" + sensorTotIndex.ToString();
            textBlockSensor.Text = "0";
            textBlockSensor.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            textBlockSensor.Foreground = SensorGUI.BrushSensorNormal;
            textBlockSensor.FontWeight = FontWeights.Bold;
            textBlockSensor.FontSize = 17;
            //textBlockSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            textBlockSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            textBlockSensor.ContextMenu = this.CreateContextMenuTextBox(sensorTotIndex);
            //textBlockSensor.DataContext = this;
            //Binding binding = new Binding("Value");
            //binding.Converter = SensorGUI.ValueToValueRound;

            //if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Clock)
            //{

            //    if (this.Name.StartsWith("Bus"))
            //        binding.ConverterParameter = new string[2] { this.Name + ": ", "mhz" };
            //    else
            //        binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "mhz" };

            //}
            //else if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Load)
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "%" };
            //else if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Temperature)
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "*C" };
            //else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Clock)
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "mhz" };
            //else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Fan)
            //    binding.ConverterParameter = new string[2] { "Fan: ", "rpm" };
            //else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Control)
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "%" };
            //else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Load)
            //{

            //    if (this.Name.Substring(4).StartsWith("Memory Controller"))
            //        binding.ConverterParameter = new string[2] { this.Name.Substring(4, 12) + ": ", "%" };
            //    else
            //        binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "%" };

            //}
            //else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "*C" };
            //else if (this.HardwareGUI.HardwareType == HardwareType.HDD)
            //{
                
            //    if (this.SensorType == SensorType.Temperature)
            //        binding.ConverterParameter = new string[2] { this.Name + ": ", "*C" };
            //    else
            //        binding.ConverterParameter = new string[2] { this.Name + ": ", "%" };

            //}
            //else
            //    binding.ConverterParameter = new string[2] { this.Name.Substring(4) + ": ", "" };

            //textBlockSensor.SetBinding(TextBlock.TextProperty, binding);

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    binding = new Binding("Value");
            //    binding.Converter = SensorGUI.TextBlockTempValueToForegroundConverter;
            //    binding.ConverterParameter = this;
            //    textBlockSensor.SetBinding(TextBlock.ForegroundProperty, binding);
            //}

            this.TextBlock = textBlockSensor;
        }

        public DecadeVuMeter CreateDecadeVuMeter()
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            DecadeVuMeter decadeVuMeterSensor = new DecadeVuMeter();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    decadeVuMeterSensor.Height = 135;
                else
                    try { decadeVuMeterSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); }
                    catch { decadeVuMeterSensor.Height = 135; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    decadeVuMeterSensor.Width = 38;
                else
                    try { decadeVuMeterSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); }
                    catch { decadeVuMeterSensor.Width = 38; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(decadeVuMeterSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(decadeVuMeterSensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(decadeVuMeterSensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(decadeVuMeterSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(decadeVuMeterSensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch
                    {
                        Canvas.SetTop(decadeVuMeterSensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                decadeVuMeterSensor.Height = 135;
                decadeVuMeterSensor.Width = 38;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(decadeVuMeterSensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(decadeVuMeterSensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            decadeVuMeterSensor.Name = "decadeVuMeterSensor" + sensorTotIndex.ToString();
            //decadeVuMeterSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            decadeVuMeterSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            decadeVuMeterSensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //decadeVuMeterSensor.DataContext = this;
            //decadeVuMeterSensor.SetBinding(DecadeVuMeter.MaximumProperty, "Max");
            //decadeVuMeterSensor.SetBinding(DecadeVuMeter.ValueProperty, "Value");

            ////if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            ////{
            ////    Binding binding = new Binding("Value");
            ////    binding.Converter = SensorGUI.ThermometerTempValueToMecuryColorRange;
            ////    binding.ConverterParameter = this;
            ////    decadeVuMeterSensor.SetBinding(PlainThermometer.MercuryColorRangeProperty, binding);
            ////}

            return decadeVuMeterSensor;
        }

        public void CreateDial180(Dial180 dial180Sensor, string dial180ControlPrefix, int height, int width)
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;
            
            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    dial180Sensor.Height = height;
                else
                    try { dial180Sensor.Height = System.Convert.ToDouble(xmlAttribute.Value); }
                    catch { dial180Sensor.Height = height; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    dial180Sensor.Width = width;
                else
                    try { dial180Sensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { dial180Sensor.Width = width; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(dial180Sensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(dial180Sensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(dial180Sensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(dial180Sensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try 
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(dial180Sensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch 
                    { 
                        Canvas.SetTop(dial180Sensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                dial180Sensor.Height = height;
                dial180Sensor.Width = width;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(dial180Sensor, canvasLeft);

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(dial180Sensor, canvasTop);

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            this.XmlNodeSensor = null;
            dial180Sensor.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            dial180Sensor.Name = dial180ControlPrefix + sensorTotIndex.ToString();
            dial180Sensor.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            dial180Sensor.FaceTextColor = DialFaceTextColor;
            dial180Sensor.ValueTextColor = DialValueTextColor;
            //dial180Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            dial180Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            dial180Sensor.NeedleColorRange = SensorGUI.ColorPointCollectionNormalNone;
            dial180Sensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //dial180Sensor.DataContext = this;
            //dial180Sensor.SetBinding(Dial180.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToNeedleColorRange;
            //    binding.ConverterParameter = this;
            //    dial180Sensor.SetBinding(Dial180.NeedleColorRangeProperty, binding);
            //    binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToFaceColor;
            //    binding.ConverterParameter = this;
            //    dial180Sensor.SetBinding(Dial180.FaceTextColorProperty, binding);
            //}

        }

        public void CreateDial360(Dial360 dial360Sensor, string dial360ControlPrefix)
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    dial360Sensor.Height = 160;
                else
                    try { dial360Sensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { dial360Sensor.Height = 160; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    dial360Sensor.Width = 160;
                else
                    try { dial360Sensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { dial360Sensor.Width = 160; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(dial360Sensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(dial360Sensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(dial360Sensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(dial360Sensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try 
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(dial360Sensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch 
                    {
                        Canvas.SetTop(dial360Sensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                dial360Sensor.Height = 160;
                dial360Sensor.Width = 160;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(dial360Sensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(dial360Sensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            dial360Sensor.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            dial360Sensor.Name = dial360ControlPrefix + sensorTotIndex.ToString();
            dial360Sensor.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            dial360Sensor.FaceTextColor = DialFaceTextColor;
            dial360Sensor.ValueTextColor = DialValueTextColor;
            //dial360Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            dial360Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            dial360Sensor.NeedleColorRange = SensorGUI.ColorPointCollectionNormalNone;
            dial360Sensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //dial360Sensor.DataContext = this;
            //dial360Sensor.SetBinding(Dial360.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToNeedleColorRange;
            //    binding.ConverterParameter = this;
            //    dial360Sensor.SetBinding(Dial360.NeedleColorRangeProperty, binding);
            //    binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToFaceColor;
            //    binding.ConverterParameter = this;
            //    dial360Sensor.SetBinding(Dial360.FaceTextColorProperty, binding);
            //}

        }

        public void CreateDial90(Dial90 dial90Sensor, string dial90ControlPrefix, int height, int width)
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    dial90Sensor.Height = height;
                else
                    try { dial90Sensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { dial90Sensor.Height = height; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    dial90Sensor.Width = width;
                else
                    try { dial90Sensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { dial90Sensor.Width = width; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(dial90Sensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(dial90Sensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(dial90Sensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(dial90Sensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(dial90Sensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch
                    {
                        Canvas.SetTop(dial90Sensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                dial90Sensor.Height = height;
                dial90Sensor.Width = width;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(dial90Sensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(dial90Sensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            dial90Sensor.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            dial90Sensor.Name = dial90ControlPrefix + sensorTotIndex.ToString();
            dial90Sensor.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            dial90Sensor.FaceTextColor = DialFaceTextColor;
            dial90Sensor.ValueTextColor = DialValueTextColor;
            //dial90Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            dial90Sensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            dial90Sensor.NeedleColorRange = SensorGUI.ColorPointCollectionNormalNone;
            dial90Sensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //dial90Sensor.DataContext = this;
            //dial90Sensor.SetBinding(Dial90.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToNeedleColorRange;
            //    binding.ConverterParameter = this;
            //    dial90Sensor.SetBinding(Dial90.NeedleColorRangeProperty, binding);
            //    binding = new Binding("Value");
            //    binding.Converter = SensorGUI.DialTempValueToFaceColor;
            //    binding.ConverterParameter = this;
            //    dial90Sensor.SetBinding(Dial90.FaceTextColorProperty, binding);
            //}

        }

        public Odometer CreateOdometer()
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            Odometer odometerSensor = new Odometer();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                    try { odometerSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); }
                    catch { }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute != null && xmlAttribute.Value != "NaN")
                    try { odometerSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); }
                    catch { }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(odometerSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(odometerSensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(odometerSensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(odometerSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(odometerSensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch
                    {
                        Canvas.SetTop(odometerSensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(odometerSensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(odometerSensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            odometerSensor.Name = "odometerSensor" + sensorTotIndex.ToString();
            //odometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            odometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            odometerSensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //odometerSensor.DataContext = this;
            //odometerSensor.SetBinding(Odometer.InitialValueProperty, "Value");
            //odometerSensor.SetBinding(Odometer.FinalValueProperty, "Value");

            ////if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            ////{
            ////    Binding binding = new Binding("Value");
            ////    binding.Converter = SensorGUI.ThermometerTempValueToMecuryColorRange;
            ////    binding.ConverterParameter = this;
            ////    odometerSensor.SetBinding(PlainThermometer.MercuryColorRangeProperty, binding);
            ////}

            return odometerSensor;
        }

        public PlainThermometer CreatePlainThermometer()
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            PlainThermometer plainThermometerSensor = new PlainThermometer();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    plainThermometerSensor.Height = 135;
                else
                    try { plainThermometerSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { plainThermometerSensor.Height = 135; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    plainThermometerSensor.Width = 30;
                else
                    try { plainThermometerSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { plainThermometerSensor.Width = 30; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(plainThermometerSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(plainThermometerSensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(plainThermometerSensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(plainThermometerSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try 
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(plainThermometerSensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch 
                    { 
                        Canvas.SetTop(plainThermometerSensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                plainThermometerSensor.Height = 135;
                plainThermometerSensor.Width = 30;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(plainThermometerSensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(plainThermometerSensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            plainThermometerSensor.Name = "plainThermometerSensor" + sensorTotIndex.ToString();
            //plainThermometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            plainThermometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            plainThermometerSensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            plainThermometerSensor.MercuryColorRange = ColorPointCollectionNormalBlue;
            //plainThermometerSensor.DataContext = this;
            //plainThermometerSensor.SetBinding(PlainThermometer.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.ThermometerTempValueToMecuryColorRange;
            //    binding.ConverterParameter = this;
            //    plainThermometerSensor.SetBinding(PlainThermometer.MercuryColorRangeProperty, binding);
            //}

            return plainThermometerSensor;
        }

        public System.Windows.Controls.ProgressBar CreateProgressBar()
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            System.Windows.Controls.ProgressBar progressBarSensor = new System.Windows.Controls.ProgressBar();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    progressBarSensor.Height = 50;
                try { progressBarSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { progressBarSensor.Height = 50; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    progressBarSensor.Width = 158;
                else
                    try { progressBarSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { progressBarSensor.Width = 158; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(progressBarSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(progressBarSensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(progressBarSensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(progressBarSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(progressBarSensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch
                    {
                        Canvas.SetTop(progressBarSensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                progressBarSensor.Height = 50;
                progressBarSensor.Width = 158;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(progressBarSensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(progressBarSensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            this.XmlNodeSensor = null;
            progressBarSensor.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            progressBarSensor.Name = "progressBarSensor" + sensorTotIndex.ToString();
            progressBarSensor.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            progressBarSensor.Foreground = SensorGUI.BrushSensorProgressBarNormal;
            //progressBarSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            progressBarSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            progressBarSensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            //progressBarSensor.DataContext = this;
            //progressBarSensor.SetBinding(System.Windows.Controls.ProgressBar.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.ProgressBarTempValueToForegroundConverter;
            //    binding.ConverterParameter = this;
            //    progressBarSensor.SetBinding(System.Windows.Controls.ProgressBar.ForegroundProperty, binding);
            //}

            return progressBarSensor;
        }

        public WallThermometer CreateWallThermometer()
        {
            FrameworkElement visualSensor = this.VisualSensor;
            int computerTotIndex = this.ComputerTotIndex;
            int hardwareTotIndex = this.HardwareTotIndex;
            int sensorTotIndex = this.SensorTotIndex;
            int sensorIndex = this.SensorIndex;
            //ISensor sensor = this.Sensor;
            WallThermometer wallThermometerSensor = new WallThermometer();
            XmlNode xmlNodeSensor = this.XmlNodeSensor;
            XmlAttribute xmlAttribute = null;
            double canvasLeft;
            double canvasLeftAttribute;
            double canvasTop;
            double canvasTopAttribute;

            if (visualSensor == null)
            {

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["height"];

                if (xmlAttribute == null)
                    wallThermometerSensor.Height = 144;
                try { wallThermometerSensor.Height = System.Convert.ToDouble(xmlAttribute.Value); } catch { wallThermometerSensor.Height = 144; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["width"];

                if (xmlAttribute == null)
                    wallThermometerSensor.Width = 48;
                else
                    try { wallThermometerSensor.Width = System.Convert.ToDouble(xmlAttribute.Value); } catch { wallThermometerSensor.Width = 48; }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvasleft"];

                canvasLeft = 10 + (160 * sensorIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetLeft(wallThermometerSensor, canvasLeft);

                    if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                        SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                }
                else
                    try
                    {
                        canvasLeftAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetLeft(wallThermometerSensor, canvasLeftAttribute);

                        if (SensorGUI.MaxSensorsWidth < canvasLeftAttribute + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeftAttribute + 160;

                    }
                    catch
                    {
                        Canvas.SetLeft(wallThermometerSensor, canvasLeft);

                        if (SensorGUI.MaxSensorsWidth < canvasLeft + 160)
                            SensorGUI.MaxSensorsWidth = canvasLeft + 160;

                    }

                if (xmlNodeSensor != null)
                    xmlAttribute = xmlNodeSensor.Attributes["canvastop"];

                canvasTop = 40 + (23 * (computerTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (23 * (hardwareTotIndex + 1)) + (50 * hardwareTotIndex);

                if (xmlAttribute == null)
                {
                    Canvas.SetTop(wallThermometerSensor, canvasTop);

                    if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                        SensorGUI.MaxSensorsHeight = canvasTop + 50;

                }
                else
                    try 
                    {
                        canvasTopAttribute = System.Convert.ToDouble(xmlAttribute.Value);
                        Canvas.SetTop(wallThermometerSensor, canvasTopAttribute);

                        if (SensorGUI.MaxSensorsHeight < canvasTopAttribute + 50)
                            SensorGUI.MaxSensorsHeight = canvasTopAttribute + 50;

                    }
                    catch 
                    {
                        Canvas.SetTop(wallThermometerSensor, canvasTop);

                        if (SensorGUI.MaxSensorsHeight < canvasTop + 50)
                            SensorGUI.MaxSensorsHeight = canvasTop + 50;

                    }

            }
            else
            {
                wallThermometerSensor.Height = 144;
                wallThermometerSensor.Width = 48;
                canvasLeft = Canvas.GetLeft(visualSensor);
                Canvas.SetLeft(wallThermometerSensor, Canvas.GetLeft(visualSensor));

                if (SensorGUI.MaxSensorsWidth < canvasLeft)
                    SensorGUI.MaxSensorsWidth = canvasLeft;

                canvasTop = Canvas.GetTop(visualSensor);
                Canvas.SetTop(wallThermometerSensor, Canvas.GetTop(visualSensor));

                if (SensorGUI.MaxSensorsHeight < canvasTop)
                    SensorGUI.MaxSensorsHeight = canvasTop;

            }

            wallThermometerSensor.Name = "wallThermometerSensor" + sensorTotIndex.ToString();
            //wallThermometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorType.ToString();
            wallThermometerSensor.ToolTip = HardwareGUI.ComputerGUI.Name + "." + HardwareGUI.Name + "." + this.Name + "." + this.SensorTypeString;
            wallThermometerSensor.ContextMenu = CreateContextMenuSensor(sensorTotIndex);
            wallThermometerSensor.MercuryColorRange = ColorPointCollectionNormalBlue;
            //wallThermometerSensor.DataContext = this;
            //wallThermometerSensor.SetBinding(WallThermometer.ValueProperty, "Value");

            //if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
            //{
            //    Binding binding = new Binding("Value");
            //    binding.Converter = SensorGUI.ThermometerTempValueToMecuryColorRange;
            //    binding.ConverterParameter = this;
            //    wallThermometerSensor.SetBinding(WallThermometer.MercuryColorRangeProperty, binding);
            //}

            return wallThermometerSensor;
        }

        //public void Refresh()
        public void Refresh(string sensorData)
        {
            //ISensor sensor = this.Sensor;

            //if (sensor.Min.HasValue)
            //    this.Min = sensor.Min.Value;

            //if (sensor.Max.HasValue)
            //    this.Max = sensor.Max.Value;

            //if (sensor.Value.HasValue)
            //    this.Value = sensor.Value.Value;
            string[] sensorDataPieces = sensorData.Split('`');
            string sensorValue = sensorDataPieces[3];

            if (sensorValue != null && sensorValue.Length > 0 && sensorValue != "NaN")
                this.Max = Convert.ToDouble(sensorValue);

            sensorValue = sensorDataPieces[2];

            if (sensorValue != null && sensorValue.Length > 0 && sensorValue != "NaN")
                this.Min = Convert.ToDouble(sensorValue);

            sensorValue = sensorDataPieces[1];

            if (sensorValue != null && sensorValue.Length > 0 && sensorValue != "NaN")
                this.Value = Convert.ToDouble(sensorValue);

        }

        private DecadeVuMeter _decadeVuMeter;
        public DecadeVuMeter DecadeVuMeter
        {

            get
            {

                if (_decadeVuMeter == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _decadeVuMeter = this.CreateDecadeVuMeter();
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_decadeVuMeter);
                                                });
                }

                return _decadeVuMeter;
            }

        }

        private Dial180 _dial180East;
        public Dial180 Dial180East
        { 

            get
            {

                if (_dial180East == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial180East = new Dial180East();
                    this.CreateDial180(_dial180East, "dial180EastSensor", 162, 92);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial180East);
                                                });
                }

                return _dial180East; 
            } 

        }

        private Dial180 _dial180North;
        public Dial180 Dial180North
        { 

            get
            {

                if (_dial180North == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial180North = new Dial180North();
                    this.CreateDial180(_dial180North, "dial180NorthSensor", 92, 162);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial180North);
                                                });
                }

                return _dial180North; 
            } 

        }

        private Dial180 _dial180South;
        public Dial180 Dial180South
        {

            get
            {

                if (_dial180South == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial180South = new Dial180South();
                    this.CreateDial180(_dial180South, "dial180SouthSensor", 90, 162);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial180South);
                                                });
                }

                return _dial180South;
            }

        }

        private Dial180 _dial180West;
        public Dial180 Dial180West
        {

            get
            {

                if (_dial180West == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial180West = new Dial180West();
                    this.CreateDial180(_dial180West, "dial180WestSensor", 162, 92);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial180West);
                                                });
                }

                return _dial180West;
            }

        }

        private Dial360 _dial360;
        public Dial360 Dial360
        {

            get
            {

                if (_dial360 == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial360 = new Dial360();
                    this.CreateDial360(_dial360, "dial360Sensor");
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial360);
                                                });
                }

                return _dial360;
            }

        }

        private Dial90 _dial90East;
        public Dial90 Dial90East
        {

            get
            {

                if (_dial90East == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90East = new Dial90East();
                    this.CreateDial90(_dial90East, "dial90EastSensor", 100, 192);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90East);
                                                });
                }

                return _dial90East;
            }

        }

        private Dial90 _dial90North;
        public Dial90 Dial90North
        {

            get
            {

                if (_dial90North == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90North = new Dial90North();
                    this.CreateDial90(_dial90North, "dial90NorthSensor", 100, 137);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90North);
                                                });
                }

                return _dial90North;
            }

        }

        private Dial90 _dial90NorthEast;
        public Dial90 Dial90NorthEast
        {

            get
            {

                if (_dial90NorthEast == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90NorthEast = new Dial90NorthEast();
                    this.CreateDial90(_dial90NorthEast, "dial90NorthEastSensor", 102, 100);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90NorthEast);
                                                });
                }

                return _dial90NorthEast;
            }

        }

        private Dial90 _dial90NorthWest;
        public Dial90 Dial90NorthWest
        {

            get
            {

                if (_dial90NorthWest == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90NorthWest = new Dial90NorthWest();
                    this.CreateDial90(_dial90NorthWest, "dial90NorthWestSensor", 100, 100);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90NorthWest);
                                                });
                }

                return _dial90NorthWest;
            }

        }

        private Dial90 _dial90South;
        public Dial90 Dial90South
        {

            get
            {

                if (_dial90South == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90South = new Dial90South();
                    this.CreateDial90(_dial90South, "dial90SouthSensor", 100, 137);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90South);
                                                });
                }

                return _dial90South;
            }

        }

        private Dial90 _dial90SouthEast;
        public Dial90 Dial90SouthEast
        {

            get
            {

                if (_dial90SouthEast == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90SouthEast = new Dial90SouthEast();
                    this.CreateDial90(_dial90SouthEast, "dial90SouthEastSensor", 100, 100);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90SouthEast);
                                                });
                }

                return _dial90SouthEast;
            }

        }

        private Dial90 _dial90SouthWest;
        public Dial90 Dial90SouthWest
        {

            get
            {

                if (_dial90SouthWest == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90SouthWest = new Dial90SouthWest();
                    this.CreateDial90(_dial90SouthWest, "dial90SouthWestSensor", 100, 100);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90SouthWest);
                                                });
                }

                return _dial90SouthWest;
            }

        }

        private Dial90 _dial90West;
        public Dial90 Dial90West
        {

            get
            {

                if (_dial90West == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _dial90West = new Dial90West();
                    this.CreateDial90(_dial90West, "dial90WestSensor", 142, 100);
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_dial90West);
                                                });
                }

                return _dial90West;
            }

        }

        private Odometer _odometer;
        public Odometer Odometer
        {

            get
            {

                if (_odometer == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _odometer = this.CreateOdometer();
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_odometer);
                                                });
                }

                return _odometer;
            }

        }

        private PlainThermometer _plainThermometer;
        public PlainThermometer PlainThermometer
        {

            get
            {

                if (_plainThermometer == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _plainThermometer = this.CreatePlainThermometer();
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_plainThermometer);
                                                });
                }

                return _plainThermometer;
            }

        }

        private System.Windows.Controls.ProgressBar _progressBar;
        public System.Windows.Controls.ProgressBar ProgressBar
        {

            get
            {

                if (_progressBar == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _progressBar = this.CreateProgressBar();
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_progressBar);
                                                });
                }

                return _progressBar;
            }

        }

        private WallThermometer _wallThermometer;
        public WallThermometer WallThermometer
        {

            get
            {

                if (_wallThermometer == null)
                {
                    Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    _wallThermometer = this.CreateWallThermometer();
                    merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                                                (NoArgDelegate)delegate
                                                {
                                                    merLANMainCanvas.Children.Add(_wallThermometer);
                                                });
                }

                return _wallThermometer;
            }

        }

        private bool _enabled;
        public bool Enabled
        {
            get { return _enabled; }

            set 
            { 
                _enabled = value; 
            } // OnPropertyChanged("Enabled"); }

        }

        private double _value;
        private string[] _parameter = null;
        public double Value 
        { 
            get { return _value; } 

            set 
            { 
                Canvas merLANMainCanvas = this.MerLANMainCanvas;
                _value = value;

                if (this.TextBlock != null)
                {

                    if (_parameter == null)
                    {
                        if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Clock)
                        {

                            if (this.Name.StartsWith("Bus"))
                                _parameter = new string[2] { this.Name + ": ", "mhz" };
                            else
                                _parameter = new string[2] { this.Name.Substring(4) + ": ", "mhz" };

                        }
                        else if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Load)
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "%" };
                        else if (this.HardwareGUI.HardwareType == HardwareType.CPU && this.SensorType == SensorType.Temperature)
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "*C" };
                        else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Clock)
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "mhz" };
                        else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Fan)
                            _parameter = new string[2] { "Fan: ", "rpm" };
                        else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Control)
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "%" };
                        else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Load)
                        {

                            if (this.Name.Substring(4).StartsWith("Memory Controller"))
                                _parameter = new string[2] { this.Name.Substring(4, 12) + ": ", "%" };
                            else
                                _parameter = new string[2] { this.Name.Substring(4) + ": ", "%" };

                        }
                        else if ((this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "*C" };
                        else if (this.HardwareGUI.HardwareType == HardwareType.HDD)
                        {

                            if (this.SensorType == SensorType.Temperature)
                                _parameter = new string[2] { this.Name + ": ", "*C" };
                            else
                                _parameter = new string[2] { this.Name + ": ", "%" };

                        }
                        else
                            _parameter = new string[2] { this.Name.Substring(4) + ": ", "" };

                    }

                    //merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                    //                            (NoArgDelegate)delegate
                    //                            {
                                                    this.TextBlock.Text = (string)SensorGUI.ValueToValueRound.Convert(value, null, _parameter, null);

                                                    if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                        this.TextBlock.Foreground = (Brush)SensorGUI.TextBlockTempValueToForegroundConverter.Convert(value, null, this, null);
                    //                            });

                }

                if (this.VisualSensor != null)
                {

                    //merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                    //                            (NoArgDelegate)delegate
                    //                            {
                                                    if (this.VisualSensor is WallThermometer)
                                                    {
                                                        WallThermometer wallThermometerSensor = (WallThermometer)this.VisualSensor;
                                                        wallThermometerSensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                            wallThermometerSensor.MercuryColorRange = (ColorPointCollection)SensorGUI.ThermometerTempValueToMecuryColorRange.Convert(value, null, this, null);

                                                    }
                                                    else if (this.VisualSensor is System.Windows.Controls.ProgressBar)
                                                    {
                                                        System.Windows.Controls.ProgressBar progressBarSensor = (System.Windows.Controls.ProgressBar)this.VisualSensor;
                                                        progressBarSensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                            progressBarSensor.Foreground = (Brush)SensorGUI.ProgressBarTempValueToForegroundConverter.Convert(value, null, this, null);

                                                    }
                                                    else if (this.VisualSensor is PlainThermometer)
                                                    {
                                                        PlainThermometer plainThermometerSensor = (PlainThermometer)this.VisualSensor;
                                                        plainThermometerSensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                            plainThermometerSensor.MercuryColorRange = (ColorPointCollection)SensorGUI.ThermometerTempValueToMecuryColorRange.Convert(value, null, this, null);

                                                    }
                                                    else if (this.VisualSensor is Odometer)
                                                    {
                                                        Odometer odometerSensor = (Odometer)this.VisualSensor;
                                                        odometerSensor.InitialValue = System.Convert.ToInt32(value);
                                                        odometerSensor.FinalValue = System.Convert.ToInt32(value);
                                                    }
                                                    else if (this.VisualSensor is Dial90)
                                                    {
                                                        Dial90 dial90Sensor = (Dial90)this.VisualSensor;
                                                        dial90Sensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                        {
                                                            dial90Sensor.NeedleColorRange = (ColorPointCollection)SensorGUI.DialTempValueToNeedleColorRange.Convert(value, null, this, null);
                                                            dial90Sensor.FaceTextColor = (Color)SensorGUI.DialTempValueToFaceColor.Convert(value, null, this, null);
                                                        }

                                                    }
                                                    else if (this.VisualSensor is Dial360)
                                                    {
                                                        Dial360 dial360Sensor = (Dial360)this.VisualSensor;
                                                        dial360Sensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                        {
                                                            dial360Sensor.NeedleColorRange = (ColorPointCollection)SensorGUI.DialTempValueToNeedleColorRange.Convert(value, null, this, null);
                                                            dial360Sensor.FaceTextColor = (Color)SensorGUI.DialTempValueToFaceColor.Convert(value, null, this, null);
                                                        }

                                                    }
                                                    else if (this.VisualSensor is Dial180)
                                                    {
                                                        Dial180 dial180Sensor = (Dial180)this.VisualSensor;
                                                        dial180Sensor.Value = value;

                                                        if ((this.HardwareGUI.HardwareType == HardwareType.CPU || this.HardwareGUI.HardwareType == HardwareType.GpuNvidia || this.HardwareGUI.HardwareType == HardwareType.GpuAti) && this.SensorType == SensorType.Temperature)
                                                        {
                                                            dial180Sensor.NeedleColorRange = (ColorPointCollection)SensorGUI.DialTempValueToNeedleColorRange.Convert(value, null, this, null);
                                                            dial180Sensor.FaceTextColor = (Color)SensorGUI.DialTempValueToFaceColor.Convert(value, null, this, null);
                                                        }

                                                    }
                                                    else if (this.VisualSensor is DecadeVuMeter)
                                                    {
                                                        DecadeVuMeter decadeVuMeterSensor = (DecadeVuMeter)this.VisualSensor;
                                                        decadeVuMeterSensor.Value = value;
                                                    }

                    //                            });

                }

            }
 
        } //OnPropertyChanged("Value"); } }

        private double _min;
        public double Min 
        { 
            get { return _min; } 
            
            set 
            { 
                _min = value; 
            } 

        } //OnPropertyChanged("Min"); } }

        private double _max;
        public double Max 
        { 
            get { return _max; } 
            
            set 
            { 
                _max = value; 

                if (this.VisualSensor is DecadeVuMeter)
                {
                    //Canvas merLANMainCanvas = this.MerLANMainCanvas;
                    //merLANMainCanvas.Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Normal,
                    //                            (NoArgDelegate)delegate
                    //                            {
                                                    DecadeVuMeter decadeVuMeterSensor = (DecadeVuMeter)this.VisualSensor;
                                                    decadeVuMeterSensor.Maximum = value;
                    //                            });
                }

            } 

        } //OnPropertyChanged("Max"); } }
        
        internal HardwareGUI HardwareGUI { get; set; }
        //public ISensor Sensor { get; set; }
        public Canvas MerLANMainCanvas { get; set; }
        public FrameworkElement VisualSensor { get; set; }
        public int ComputerTotIndex { get; set; }
        public int HardwareTotIndex { get; set; }
        public int SensorTotIndex { get; set; }
        public int SensorIndex { get; set; }
        public TextBlock TextBlock { get; set; }
        public static double MaxSensorsWidth { get; set; }
        public static double MaxSensorsHeight { get; set; }
        public string Name { get; set; }
        public string Identifier { get; set; }
        public SensorType SensorType { get; set; }
        public string SensorTypeString { get; set; }
        public XmlNode XmlNodeSensor { get; set; }
        public bool TextboxHidden { get; set; }
        public bool SensorHidden { get; set; }
    }

    public class TextBlockTempValueToForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                Brush brush;
                SensorGUI sensorGUI = (SensorGUI)parameter;
                double floatValue = (double)value;

                switch (sensorGUI.SensorType)
                {

                    case SensorType.Fan:

                        if (floatValue < 30)
                            brush = SensorGUI.BrushSensorAlert;
                        else if (floatValue < 40)
                            brush = SensorGUI.BrushSensorCaution;
                        else
                            brush = SensorGUI.BrushSensorNormal;

                        break;

                    default:

                        if (floatValue > 80)
                            brush = SensorGUI.BrushSensorAlert;
                        else if (floatValue > 60)
                            brush = SensorGUI.BrushSensorCaution;
                        else
                            brush = SensorGUI.BrushSensorNormal;

                        break;

                }

                return brush;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class ProgressBarTempValueToForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                Brush brush;
                SensorGUI sensorGUI = (SensorGUI)parameter;
                double floatValue = (double)value;

                switch (sensorGUI.SensorType)
                {

                    case SensorType.Fan:

                        if (floatValue < 30)
                            brush = SensorGUI.BrushSensorProgressBarAlert;
                        else if (floatValue < 40)
                            brush = SensorGUI.BrushSensorProgressBarCaution;
                        else
                            brush = SensorGUI.BrushSensorProgressBarNormal;

                        break;

                    default:

                        if (floatValue > 80)
                            brush = SensorGUI.BrushSensorProgressBarAlert;
                        else if (floatValue > 60)
                            brush = SensorGUI.BrushSensorProgressBarCaution;
                        else
                            brush = SensorGUI.BrushSensorProgressBarNormal;

                        break;

                }

                return brush;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class ThermometerTempValueToMecuryColorRange : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                ColorPointCollection colorPointCollection;
                SensorGUI sensorGUI = (SensorGUI)parameter;
                double floatValue = (double)value;

                switch (sensorGUI.SensorType)
                {

                    case SensorType.Fan:

                        if (floatValue < 30)
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalNone;
                        else if (floatValue < 40)
                            colorPointCollection = SensorGUI.ColorPointCollectionCaution;
                        else
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalBlue;

                        break;

                    default:

                        if (floatValue > 80)
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalNone;
                        else if (floatValue > 60)
                            colorPointCollection = SensorGUI.ColorPointCollectionCaution;
                        else
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalBlue;

                        break;

                }

                return colorPointCollection;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class DialTempValueToNeedleColorRange : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                ColorPointCollection colorPointCollection;
                SensorGUI sensorGUI = (SensorGUI)parameter;
                double floatValue = (double)value;

                switch (sensorGUI.SensorType)
                {

                    case SensorType.Fan:

                        if (floatValue < 30)
                            colorPointCollection = SensorGUI.ColorPointCollectionAlert;
                        else if (floatValue < 40)
                            colorPointCollection = SensorGUI.ColorPointCollectionCaution;
                        else
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalNone;

                        break;

                    default:

                        if (floatValue > 80)
                            colorPointCollection = SensorGUI.ColorPointCollectionAlert;
                        else if (floatValue > 60)
                            colorPointCollection = SensorGUI.ColorPointCollectionCaution;
                        else
                            colorPointCollection = SensorGUI.ColorPointCollectionNormalNone;

                        break;

                }

                return colorPointCollection;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class DialTempValueToFaceColor : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                Color color;
                SensorGUI sensorGUI = (SensorGUI)parameter;
                double floatValue = (double)value;

                switch (sensorGUI.SensorType)
                {

                    case SensorType.Fan:

                        if (floatValue < 30)
                            color = Colors.Red;
                        else if (floatValue < 40)
                            color = Colors.Orange;
                        else
                            color = Colors.White;

                        break;

                    default:

                        if (floatValue > 80)
                            color = Colors.Red;
                        else if (floatValue > 60)
                            color = Colors.Orange;
                        else
                            color = Colors.White;

                        break;

                }

                return color;
            }

            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter,
                                  CultureInfo culture)
        {
            throw new NotImplementedException();
        }

    }

    public class ValueToValueRound : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
                              CultureInfo culture)
        {
            if (value is double)
            {
                string[] valueParts = (string[])parameter;
                return valueParts[0] + System.Math.Round(System.Convert.ToDouble(value)).ToString() + valueParts[1];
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
