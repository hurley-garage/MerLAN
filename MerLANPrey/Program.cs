using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

//using System.Runtime.Remoting.Channels.Tcp;
//using System.Runtime.Remoting.Channels;
//using System.Runtime.Remoting;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Net;
using System.IO;

using System.Threading;

using HardwareMonitor;
using HardwareMonitor.Hardware;
using HardwareMonitor.GUI;

using MerLANLib;

namespace MerLANPrey
{

    class Program
    {

        static void Main(string[] args)
        {
            //TcpChannel _myChannel;
            //_myChannel = new TcpChannel(8715);
            //ChannelServices.RegisterChannel(_myChannel, false);
            //Type objectType = typeof(ComputerProxy);
            //RemotingConfiguration.RegisterWellKnownServiceType(objectType, "ComputerProxy", WellKnownObjectMode.Singleton);
            string baseAddress = "http://" + Environment.MachineName + ":8715";
            ServiceHost host = new ServiceHost(typeof(ComputerProxy), new Uri(baseAddress));
            ServiceEndpoint endpoint = host.AddServiceEndpoint(typeof(ComputerProxy), new WebHttpBinding(), "");
            endpoint.Behaviors.Add(new WebHttpBehavior());
            host.Open();

            ThreadComputer threadComputer = new ThreadComputer();
            Thread thread = new Thread(new ThreadStart(threadComputer.Refreh));
            thread.Start();

            Console.WriteLine("Press 'Enter' key to stop/shutdown");
            Console.ReadLine();
            Thread.Sleep(1);

            threadComputer.Stop = true;
            thread.Interrupt();
            Thread.Sleep(1);
            thread.Join();
            threadComputer = null;
            thread = null;
            MyPing.PingClose();
            host.Close();
        }

    }

    public class ThreadComputer
    {
        public bool Stop { get; set; }

        public void Refreh()
        {
            try
            {
                //ComputerProxy computerProxy = (ComputerProxy)Activator.GetObject(typeof(ComputerProxy), "tcp://localhost:8715/ComputerProxy");
                string baseAddress = "http://" + Environment.MachineName + ":8715";
                HttpWebRequest req; // = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/Refresh");
                //req.Method = "GET"; // "POST";
                //req.ContentType = "application/xml; charset=utf-8";
                //string reqBody = ""; //@"<TextBlock x:Name=""text"" IsHitTestVisible=""false"" Text=""Hello"" Foreground=""black"" xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"" xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""/>";
                //byte[] reqBodyBytes = Encoding.UTF8.GetBytes(reqBody);
                //Stream reqStream = req.GetRequestStream();
                //reqStream.Write(reqBodyBytes, 0, reqBodyBytes.Length);
                //reqStream.Close();
                HttpWebResponse resp;
                //HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
                //Console.WriteLine("HTTP/{0} {1} {2}", resp.ProtocolVersion, (int)resp.StatusCode, resp.StatusDescription);
                //Console.WriteLine(new StreamReader(resp.GetResponseStream()).ReadToEnd());

                while (!this.Stop)
                {
                    Thread.Sleep(500);

                    if (!this.Stop)
                    {
                        //computerProxy.Refresh();
                        req = (HttpWebRequest)HttpWebRequest.Create(baseAddress + "/Refresh");
                        req.Method = "GET"; // "POST";
                        resp = (HttpWebResponse)req.GetResponse();
                        resp.Close();
                    }

                }

            }
            catch (ThreadInterruptedException) { }

        }

    }

}
