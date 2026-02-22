using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace chat_server
{
    public class ChatServer
    {
        private IPEndPoint clientEndPoint = null;
        private UdpClient server;

        private List<string> history = new List<string>();
        private HashSet<IPEndPoint> members = new HashSet<IPEndPoint>();

        public ChatServer(string host, short port)
        {
            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse(host), port);
            server = new UdpClient(serverEndPoint);
        }

        public void SendMessage(string message)
        {
            history.Add(message);

            byte[] data = Encoding.UTF8.GetBytes(message);

            foreach (var member in members)
            {
                server.SendAsync(data, data.Length, member);
            }
        }
        public void Join(IPEndPoint endPoint)
        {
            members.Add(endPoint);
        }
        public void Leave(IPEndPoint endPoint)
        {
            members.Remove(endPoint);
        }

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("Waiting for the request...");

                byte[] request = server.Receive(ref clientEndPoint);

                string message = Encoding.UTF8.GetString(request);
                Console.WriteLine($"Got a message: {message} from {clientEndPoint}");

                switch (message)
                {
                    case "<join>":
                        Join(clientEndPoint);
                        break;

                    case "<leave>":
                        Leave(clientEndPoint);
                        break;

                    default:
                        SendMessage(message);
                        break;
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ChatServer server = new ChatServer("192.168.0.107", 3344);
            server.Start();
        }
    }
}
