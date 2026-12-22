Pre-requisite .Net 4.0 can be downloaded from here: http://www.microsoft.com/downloads/en/details.aspx?FamilyID=9cfb2d51-5ff4-4491-b0e5-b386f32c0992&displaylang=en
 
Install/Run Steps
 1) Unzip the MerLAN.zip to let's say C:\MerLAN (where you want it).
 2) Then start the MerLANPrey.exe (Make sure you start it from the folder it's in or if you use a shortcut set the working directory to C:\MerLAN or where you unzipped it).
 3) Repeat this process on all machines you want to monitor/watch.
 4) Then on the PC you want to monitor all your PCs from run MerLAN.exe (Make sure you start it from the folder it's in or if you use a shortcut set the working directory to C:\MerLAN or where you unzipped it).
 
The new architecture uses REST instead of .Net Remoting to comunicate.  You can now code your own front ends however you want.  To access MerLANPrey on a PC here are the urls you need:

Where MyPCName is an IP address or name of you PC below.

These are URLs to get all the computer hardware data/info, you only need to call this once
http://MyPCName:8715/ComputerData - returns a string
http://MyPCName:8715/ComputerData/Xml - returns XML
http://MyPCName:8715/ComputerData/Json - returns JSON objects

These are URLs to get all the computer hardware data/info, you call this to get sensor updates
http://MyPCName:8715/SensorData - returns a string
http://MyPCName:8715/SensorData/Xml - returns XML
http://MyPCName:8715/SensorData/Json - returns JSON objects

http://MyPCName:8715/PingStart/HostToPing - starts a ping from the computer you send this to to HostToPing (IP or computer name)
http://MyPCName:8715/PingGetAvg/HostToPing - gets ping avg response time from the computer you send this to to HostToPing (IP or computer name)
http://MyPCName:8715/PingStop/HostToPing - stops a ping from the computer you send this to to HostToPing (IP or computer name)

XML for adding a ping to the GUI (edit MerLAN.xml):
      <Softwares>
        <Software identifier="db7eed5a-4617-4a0f-b4ff-3b9439176fa8" name="www.google.com" type="Ping" canvasleft="2" canvastop="635" height="23" width="NaN" enabled="True" />
      </Softwares>

	  idenitifer - any unique string the software will use GUIDS once the GUI is enabled to add these for you
	  name - HostToPing (IP or computer name)
	  canvas settings are where it shows up on the GUI
	  height and width leave alone
	  enabled leave alone

Known issues:
	Some (one or more) of the custom open source control implementations leak memory in the GUI.

 MerLAN samples code from the following:
 OpenHardwareMonitor (Used as is)
 ColorfulFirewaorks (Used as is)
 NetworkBrowser (Used as is)
 WPF Drag-and-Drop Smorgasboard (Used as is)
 Silverlight and WPF Dashboards and Gauges (Used as is)
 
 