using System.Drawing;
using System.Windows.Forms;

namespace Konnex_Client.Components
{
    public class MessageItem : Panel
    {
        public MessageItem(string msg, bool isMe)
        {
            this.AutoSize = true;
            this.Padding = new Padding(10);

            Label lbl = new Label();
            lbl.Text = msg;
            lbl.AutoSize = true;

            this.BackColor = isMe ? Color.LightBlue : Color.LightGray;
            this.Controls.Add(lbl);
        }
    }
}