using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SocketChatServer
{
    class Program
    {
        static List<Socket> clientSockets = new List<Socket>();
        static object lockObj = new object();
        static void Main(string[] args)
        {
            Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            serverSocket.Bind(new IPEndPoint(IPAddress.Any, 5000));
            serverSocket.Listen(10);

            Console.WriteLine("Sunucu başlatıldı.İşlemciler bekleniyor...");

            while (true)
            {
                Socket clientSocket = serverSocket.Accept();
                Console.WriteLine("Yeni bir istemci bağlandı.");

                lock (lockObj)
                {
                    clientSockets.Add(clientSocket);
                }

                Thread clientThread = new Thread(() => HandleClient(clientSocket));
                clientThread.Start();
            }
        }
        static void HandleClient(Socket clientSocket)
        {
            byte[] buffer = new byte[1024];
            int received;

            try
            {
                while ((received = clientSocket.Receive(buffer)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, received);
                    Console.WriteLine("Gelen mesaj: " + message);

                    BroadcastMessage(message, clientSocket);
                }
            }
            catch
            {
                Console.WriteLine("İstemci bağlantısı kesildi.");
            }
            finally
            {
                lock (lockObj)
                {
                    clientSockets.Remove(clientSocket);
                }
                clientSocket.Close();
            }
                
            
        }
        static void BroadcastMessage(string message, Socket senderSocket)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            lock (lockObj )
            {
                foreach (Socket socket in clientSockets.ToList())
                {
                    if (socket != senderSocket)
                    {
                        try
                        {
                            socket.Send(data);
                        }
                        catch
                        {
                            clientSockets.Remove(socket);
                            socket.Close();
                        }
                    }
                }
            }

        }
    }
}
