using System;

namespace Konnex_Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Konnex Server";

            ServerCore server = new ServerCore();
            server.Start(6000);

            Console.WriteLine("Server dang chay... Nhan ENTER de tat");
            Console.ReadLine();
        }
    }
}