using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading;
using System.Net;
using System.Net.Sockets;

using MerLANLib.Ping;

namespace MerLANLib
{

    public class MyPing
    {
        private static Dictionary<string, ThreadPing> _threadPings = new Dictionary<string, ThreadPing>();

        public static void PingClose()
        {

            foreach (string hostName in _threadPings.Keys)
                PingStop(hostName);

        }

        public static void PingStop(string hostName)
        {

            if (hostName != null)
            {
                ThreadPing threadPing = null;
                //Thread thread = null;

                try
                {
                    threadPing = _threadPings[hostName];
                }
                catch (KeyNotFoundException) { }

                if (threadPing != null)
                {
                    threadPing.Stop = true;
                    threadPing.Thread.Interrupt();
                    Thread.Sleep(1);
                    threadPing.Thread.Join();
                }

            }

        }

        public static void PingStart(string hostName)
        {
            MyPing.PingStop(hostName);
            ThreadPing threadPing = null;

            try
            {
                threadPing = _threadPings[hostName];
            }
            catch (KeyNotFoundException) { }

            if (threadPing == null)
            {
                threadPing = new ThreadPing(hostName);
                _threadPings.Add(hostName, threadPing);
                Thread thread = new Thread(new ThreadStart(threadPing.Refreh));
                threadPing.Thread = thread;
                thread.Start();
            }

        }

        public static double PingGetAvg(string hostName)
        {
            int pingAvg = 0;

            if (hostName != null)
            {
                int pingTimeInMs = 0;
                int pingCount = 0;
                ThreadPing threadPing = null;

                try
                {
                    threadPing = _threadPings[hostName];
                }
                catch (KeyNotFoundException) { }

                if (threadPing != null)
                {
                    PingResponse lastPingResponse = threadPing.LastPingResponse;

                    if (lastPingResponse != null)
                        foreach (int responseTime in lastPingResponse.ResponseTimes)
                        {
                            pingTimeInMs += responseTime;
                            pingCount += 1;
                        }

                }

                if (pingCount > 0)
                    pingAvg = pingTimeInMs / pingCount;

            }

            return pingAvg;
        }

        public static string PingGetErrorMessage(string hostName)
        {
            string errorMessage;

            if (hostName == null)
                errorMessage = "Invalid host name, it was null.";
            else
            {
                ThreadPing threadPing = null;

                try
                {
                    threadPing = _threadPings[hostName];
                }
                catch (KeyNotFoundException) { }

                if (threadPing != null)
                {
                    PingResponse lastPingResponse = threadPing.LastPingResponse;

                    if (lastPingResponse != null)
                        errorMessage = lastPingResponse.ErrorMessage;
                    else
                        errorMessage = "No last response for host '" + hostName + "'.";

                }
                else
                    errorMessage = "No host '" + hostName + "' exists, this should never happen.";

            }

            return errorMessage;
        }

    }

    public class ThreadPing
    {
        private string _hostName;
        private IPHostEntry _host;
        IPEndPoint _ipEndPoint;
        PingResponse _lastPingResponse;

        public ThreadPing(string hostName)
        {
            _hostName = hostName;
            _host = NetworkUtilities.ResolveHost(_hostName);
            _ipEndPoint = new IPEndPoint(_host.AddressList[0], 0);
        }

        public Thread Thread { get; set; }
        public bool Stop { get; set; }
        public PingResponse LastPingResponse { get { return _lastPingResponse; } }

        public void Refreh()
        {

            try
            {
                PingResponse pingResponse = null;

                while (!this.Stop)
                {
                    pingResponse = PingHost(_ipEndPoint, 4);
                    _lastPingResponse = pingResponse;

                    if (!this.Stop)
                        Thread.Sleep(500);

                }

            }
            catch (ThreadInterruptedException) { }

        }

        private const int SOCKET_ERROR = -1;
        private int pingTimeout = 1000;
        private PingResponse PingHost(IPEndPoint serverEndPoint, int pingCount)
        {
            PingResponse response = new PingResponse();

            try
            {
                //Initialize a Socket of the Type ICMP
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Raw, ProtocolType.Icmp);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, this.pingTimeout);

                // Set the receiving endpoint to the client machine
                IPHostEntry clientHostEntry = Dns.GetHostByName(Dns.GetHostName());
                EndPoint clientEndPoint = (new IPEndPoint(clientHostEntry.AddressList[0], 0));

                //Create icmp packet
                IcmpPacket packet = new IcmpPacket();

                // Convert icmp packet to byte array to send over socket
                byte[] sendBuffer = packet.ToByteArray();
                if (sendBuffer == null)
                {
                    response.PingResult = PingResponseType.InternalError;
                    response.ErrorMessage = "Could not copy ICMP packet to byte array";
                }
                else
                {
                    response = SendPackets(socket, clientEndPoint, serverEndPoint, sendBuffer, pingCount);
                }

            }
            catch (Exception ex)
            {
                response.PingResult = PingResponseType.InternalError;
                response.ErrorMessage = ex.Message;
            }

            return response;
        }

        private PingResponse SendPackets(Socket socket, EndPoint client, EndPoint server, byte[] sendBuffer, int pingCount)
        {
            //Initialize PingResponse object
            PingResponse response = new PingResponse(pingCount);
            PingResponseType result = PingResponseType.Ok;

            byte[] receiveBuffer = new Byte[256];
            int byteCount = 0;
            int start = 0;
            int stop = 0;
            response.PacketsReceived = 0;
            response.PacketsSent = 0;

            response.ServerEndPoint = (IPEndPoint)server;
            response.ClientEndPoint = (IPEndPoint)client;

            try
            {

                for (int i = 0; i < pingCount; i++)
                {
                    // Initialize the buffers. The receive buffer is the size of the
                    // ICMP header plus the IP header (20 bytes)
                    receiveBuffer = new Byte[256];
                    byteCount = 0;
                    response.PacketsSent++;

                    //try
                    //{
                    // Start timing
                    start = Environment.TickCount;

                    //send the Packet over the socket
                    byteCount = socket.SendTo(sendBuffer, IcmpPacket.ICMP_PACKET_SIZE, SocketFlags.None, server);

                    if (byteCount == SOCKET_ERROR)
                    {
                        result = PingResponseType.ConnectionError;
                        response.ResponseTimes[i] = Constants.InvalidInt;
                    }
                    else
                    {
                        //ReceiveFrom will block while waiting for data
                        byteCount = socket.ReceiveFrom(receiveBuffer, 256, SocketFlags.None, ref client);

                        // stop timing
                        stop = System.Environment.TickCount;

                        if (byteCount == SOCKET_ERROR)
                        {
                            result = PingResponseType.ConnectionError;
                            response.ResponseTimes[i] = Constants.InvalidInt;
                        }
                        else if ((stop - start) > pingTimeout)
                        {
                            result = PingResponseType.RequestTimedOut;
                            response.ResponseTimes[i] = Constants.InvalidInt;
                        }
                        else if (byteCount > 0)
                        {
                            //Record time
                            response.ResponseTimes[i] = stop - start;
                            response.PacketsReceived++;
                        }
                    }

                    //}
                    //catch (Exception ex)
                    //{
                    //}

                }
            }
            finally
            {
                //close the socket
                socket.Close();
            }

            response.PingResult = result;
            return response;
        }

    }

}
