using System.Drawing;
using System.Windows.Forms;

namespace sapper
{
    public class LoginForm : Form
    {
        TextBox txtName = new TextBox();

        public string PlayerName { get { return txtName.Text.Trim(); } }

        public LoginForm()
        {
            Text = "Вход игрока";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(280, 110);

            var lbl = new Label { Text = "Имя игрока:", Location = new Point(15, 15), AutoSize = true };
            txtName.Location = new Point(15, 38);
            txtName.Width = 250;
            txtName.MaxLength = 50;

            var btn = new Button
            {
                Text = "Играть",
                Location = new Point(165, 70),
                Size = new Size(100, 28)
            };
            btn.Click += (s, e) =>
            {
                if (PlayerName.Length == 0)
                {
                    MessageBox.Show("Введите имя.");
                    return;
                }
                DialogResult = DialogResult.OK;
            };

            Controls.AddRange(new Control[] { lbl, txtName, btn });
            AcceptButton = btn;
        }
    }
}