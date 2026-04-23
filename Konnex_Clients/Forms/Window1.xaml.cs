using System.Windows;
using System.Windows.Documents;
using Konnex_Server.Managers;

namespace Konnex_Clients.Forms
{
    public partial class Window1 : Window
    {
        // Khởi tạo lớp quản lý User
        private UserManager userManager = new UserManager();

        public Window1()
        {
            InitializeComponent();
        }

        // Chuyển sang Panel Đăng ký (Register now / Forgot password)
        private void ShowRegister_Click(object sender, RoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            RegisterPanel.Visibility = Visibility.Visible;
        }

        // Chuyển về Panel Đăng nhập (Back to Login)
        private void ShowLogin_Click(object sender, RoutedEventArgs e)
        {
            RegisterPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        // Xử lý nút LOGIN
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Password;

            // Kiểm tra nhập thiếu trường thông tin
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                System.Windows.MessageBox.Show("Vui lòng nhập đầy đủ Username và Password!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra khớp với Database
            int loginResult = userManager.Login(user, pass);
            if (loginResult != -1) // Assuming 1 indicates a successful login
            {
                System.Windows.MessageBox.Show("Đăng nhập thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                // Tại đây bạn có thể mở Form chính của ứng dụng
            }
            else
            {
                System.Windows.MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Xử lý nút CREATE ACCOUNT
        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string user = txtRegUsername.Text.Trim();
            string pass = txtRegPassword.Password;
            string confirm = txtRegConfirmPassword.Password;

            // Kiểm tra nhập thiếu
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                System.Windows.MessageBox.Show("Vui lòng không để trống Username hoặc Password!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Kiểm tra khớp mật khẩu xác nhận
            if (pass != confirm)
            {
                System.Windows.MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Thực hiện đăng ký và update vào Database
            if (userManager.Register(user, pass))
            {
                System.Windows.MessageBox.Show($"Đăng ký thành công tài khoản: {user}\nThông tin đã được lưu vào hệ thống.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                // Sau khi thành công, reset form và quay lại trang Login
                txtRegUsername.Text = "";
                txtRegPassword.Password = "";
                txtRegConfirmPassword.Password = "";
                ShowLogin_Click(null, null);
            }
            else
            {
                System.Windows.MessageBox.Show("Đăng ký thất bại. Tên tài khoản có thể đã tồn tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Xu ly nut dong X
        private void ClosebtnLogin_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}