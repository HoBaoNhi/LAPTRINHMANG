using System;
using System.Drawing;
using System.Windows.Forms;

namespace Konnex_Client
{
    public class LoginForm : Form
    {
        TextBox txtUser, txtPass;
        Button btnLogin, btnRegister;

        ClientSocket socket = new ClientSocket();

        public LoginForm()
        {
            this.Text = "Konnex Login";
            this.Size = new Size(320, 260);
            this.StartPosition = FormStartPosition.CenterScreen;

            InitUI();

            // 🔥 Connect 1 lần duy nhất
            if (!socket.Connect("127.0.0.1", 6000))
            {
                MessageBox.Show("❌ Không kết nối được server");
                Environment.Exit(0);
            }
        }

        private void InitUI()
        {
            Label lblTitle = new Label()
            {
                Text = "KONNEX",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = true,
                Top = 10,
                Left = 100
            };

            Label lblUser = new Label() { Text = "Username", Top = 50, Left = 20 };
            Label lblPass = new Label() { Text = "Password", Top = 100, Left = 20 };

            txtUser = new TextBox() { Top = 70, Left = 20, Width = 250 };
            txtPass = new TextBox() { Top = 120, Left = 20, Width = 250, PasswordChar = '*' };

            btnLogin = new Button() { Text = "Login", Top = 160, Left = 20, Width = 110 };
            btnRegister = new Button() { Text = "Register", Top = 160, Left = 160, Width = 110 };

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtUser);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnRegister);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // 🔥 validate
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("⚠️ Nhập đầy đủ thông tin");
                return;
            }

            string res = socket.Send($"LOGIN|{txtUser.Text}|{txtPass.Text}");

            if (res.StartsWith("LOGIN_SUCCESS"))
            {
                string id = res.Split('|')[1];

                MessageBox.Show("✅ Đăng nhập thành công");

                MainForm main = new MainForm(socket, id);
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("❌ Sai tài khoản hoặc mật khẩu");
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("⚠️ Nhập đầy đủ thông tin");
                return;
            }

            string res = socket.Send($"REGISTER|{txtUser.Text}|{txtPass.Text}");

            if (res == "REGISTER_SUCCESS")
                MessageBox.Show("✅ Tạo tài khoản thành công");
            else
                MessageBox.Show("❌ Tài khoản đã tồn tại");
        }
    }
}