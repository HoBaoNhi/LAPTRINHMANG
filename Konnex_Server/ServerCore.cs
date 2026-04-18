using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Konnex_Server
{
    public class ServerCore
    {
        private TcpListener listener;

        public void Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            Console.WriteLine($"[SERVER] Đang lắng nghe tại port {port}...");

            Thread acceptThread = new Thread(AcceptClients);
            acceptThread.Start();
        }

        private void AcceptClients()
        {
            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("[CLIENT] Có client kết nối!");

                Thread clientThread = new Thread(() => HandleClient(client));
                clientThread.Start();
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    Console.WriteLine($"[RECV] {message}");

                    // Echo lại cho client
                    byte[] response = Encoding.UTF8.GetBytes("Server nhận: " + message);
                    stream.Write(response, 0, response.Length);
                }
            }
            catch
            {
                Console.WriteLine("[CLIENT] Ngắt kết nối");
            }
            finally
            {
                client.Close();
            }
        }
    }
}