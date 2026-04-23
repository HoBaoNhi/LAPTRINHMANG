using System;
using System.Windows.Forms;
using Konnex_Clients.Forms;

namespace Konnex_Clients
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Khởi tạo ứng dụng WPF
            System.Windows.Application app = new System.Windows.Application();

            // Chạy cửa sổ WPF Window1
            app.Run(new Window1());
        }
    }
}