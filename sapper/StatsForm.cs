using sapper;
using System.Drawing;
using System.Windows.Forms;

namespace sapper
{
    public class StatsForm : Form
    {
        public StatsForm(int playerId, string playerName)
        {
            Text = "Статистика";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 440);

            var lbl1 = new Label
            {
                Text = "Статистика игрока: " + playerName,
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            var grid1 = MakeGrid(new Point(10, 35), new Size(540, 130));
            grid1.DataSource = Database.GetPlayerStats(playerId);

            var lbl2 = new Label
            {
                Text = "Таблица рекордов",
                Location = new Point(10, 180),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            var grid2 = MakeGrid(new Point(10, 205), new Size(540, 225));
            grid2.DataSource = Database.GetLeaderboard();

            Controls.AddRange(new Control[] { lbl1, grid1, lbl2, grid2 });
        }

        DataGridView MakeGrid(Point loc, Size size)
        {
            return new DataGridView
            {
                Location = loc,
                Size = size,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
        }
    }
}