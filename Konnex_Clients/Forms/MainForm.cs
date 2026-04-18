using System;
using System.Drawing;
using System.Windows.Forms;
using Konnex_Client.Components;

namespace Konnex_Client
{
    public class MainForm : Form
    {
        ClientSocket socket;
        string userId;

        TextBox txtMsg, txtTarget;
        Button btnSend;
        FlowLayoutPanel chatPanel;

        public MainForm(ClientSocket s, string id)
        {
            socket = s;
            userId = id;

            this.Text = "Konnex Chat";
            this.Size = new Size(400, 400);

            txtTarget = new TextBox() { Top = 10, Left = 10, Width = 100 };
            txtMsg = new TextBox() { Top = 40, Left = 10, Width = 250 };

            btnSend = new Button() { Text = "Send", Top = 40, Left = 270 };

            chatPanel = new FlowLayoutPanel()
            {
                Top = 80,
                Left = 10,
                Width = 360,
                Height = 260,
                AutoScroll = true
            };

            btnSend.Click += BtnSend_Click;

            this.Controls.Add(txtTarget);
            this.Controls.Add(txtMsg);
            this.Controls.Add(btnSend);
            this.Controls.Add(chatPanel);
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            string msg = txtMsg.Text;

            string res = socket.Send($"SEND|{txtTarget.Text}|{msg}");

            chatPanel.Controls.Add(new MessageItem(msg, true));
        }
    }
}