using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace sapper
{
    public partial class Form1 : Form
    {
        const int CellSize = 36;
        int rows = 9, cols = 9, mines = 10;

        Button[,] buttons;
        bool[,] mine, opened, flagged;
        bool minesPlaced, gameOver;
        int openedCount, flagsCount, seconds;
        Random rnd = new Random();

        int playerId;
        string playerName;

        static readonly Color[] NumColors =
        {
            Color.Black, Color.Blue, Color.Green, Color.Red,
            Color.DarkBlue, Color.Brown, Color.Teal, Color.Black, Color.Gray
        };

        public Form1()
        {
            InitializeComponent();

            cmbLevel.SelectedIndex = 0;

            btnNewGame.Click += (s, e) => StartGame();
            cmbLevel.SelectedIndexChanged += (s, e) => StartGame();
            timer1.Tick += (s, e) =>
            {
                seconds++;
                lblTime.Text = "Время: " + seconds;
            };
            btnStats.Click += (s, e) =>
            {
                try { new StatsForm(playerId, playerName).ShowDialog(this); }
                catch (Exception ex) { MessageBox.Show("Ошибка БД: " + ex.Message); }
            };

            StartGame();
            Shown += (s, e) => Login();
        }

        // оставлен, потому что на него ссылается Form1.Designer.cs
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        void Login()
        {
            using (var f = new LoginForm())
            {
                if (f.ShowDialog() != DialogResult.OK) { Close(); return; }
                try
                {
                    playerName = f.PlayerName;
                    playerId = Database.GetOrCreatePlayer(playerName);
                    lblPlayer.Text = "Игрок: " + playerName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось подключиться к БД:\n" + ex.Message);
                    Close();
                }
            }
        }

        void SaveResult(bool won)
        {
            try { Database.SaveGame(playerId, cmbLevel.Text, seconds, won); }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить результат:\n" + ex.Message);
            }
        }

        void StartGame()
        {
            switch (cmbLevel.SelectedIndex)
            {
                case 1: rows = 16; cols = 16; mines = 40; break;
                case 2: rows = 16; cols = 30; mines = 99; break;
                default: rows = 9; cols = 9; mines = 10; break;
            }

            timer1.Stop();
            foreach (Control ctl in panelField.Controls) ctl.Dispose();
            panelField.Controls.Clear();

            panelField.Size = new Size(cols * CellSize, rows * CellSize);
            ClientSize = new Size(Math.Max(cols * CellSize, 520),
                                  panelTop.Height + rows * CellSize);
            panelField.Location = new Point((ClientSize.Width - panelField.Width) / 2,
                                            panelTop.Height);

            buttons = new Button[rows, cols];
            mine = new bool[rows, cols];
            opened = new bool[rows, cols];
            flagged = new bool[rows, cols];
            minesPlaced = gameOver = false;
            openedCount = flagsCount = seconds = 0;
            lblTime.Text = "Время: 0";
            UpdateMinesLabel();

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    var b = new Button
                    {
                        Location = new Point(c * CellSize, r * CellSize),
                        Size = new Size(CellSize, CellSize),
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        Tag = new Point(r, c),
                        TabStop = false
                    };
                    b.MouseUp += Cell_MouseUp;
                    panelField.Controls.Add(b);
                    buttons[r, c] = b;
                }
        }

        void UpdateMinesLabel()
        {
            lblMines.Text = "Мин: " + (mines - flagsCount);
        }

        void Cell_MouseUp(object sender, MouseEventArgs e)
        {
            if (gameOver) return;
            var p = (Point)((Button)sender).Tag;
            int r = p.X, c = p.Y;

            if (e.Button == MouseButtons.Right)
            {
                if (opened[r, c]) return;
                flagged[r, c] = !flagged[r, c];
                flagsCount += flagged[r, c] ? 1 : -1;
                buttons[r, c].Text = flagged[r, c] ? "🚩" : "";
                UpdateMinesLabel();
                return;
            }

            if (e.Button != MouseButtons.Left || flagged[r, c] || opened[r, c]) return;

            if (!minesPlaced)
            {
                PlaceMines(r, c);
                timer1.Start();
            }

            if (mine[r, c]) { Lose(); return; }

            Open(r, c);
            if (openedCount == rows * cols - mines) Win();
        }

        void PlaceMines(int safeR, int safeC)
        {
            int placed = 0;
            while (placed < mines)
            {
                int r = rnd.Next(rows), c = rnd.Next(cols);
                if (mine[r, c] || (r == safeR && c == safeC)) continue;
                mine[r, c] = true;
                placed++;
            }
            minesPlaced = true;
        }

        int CountNear(int r, int c)
        {
            int n = 0;
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && mine[nr, nc]) n++;
                }
            return n;
        }

        void Open(int r, int c)
        {
            if (r < 0 || r >= rows || c < 0 || c >= cols) return;
            if (opened[r, c] || flagged[r, c]) return;

            opened[r, c] = true;
            openedCount++;

            int n = CountNear(r, c);
            var b = buttons[r, c];
            b.BackColor = Color.LightGray;
            b.FlatStyle = FlatStyle.Flat;

            if (n > 0)
            {
                b.Text = n.ToString();
                b.ForeColor = NumColors[n];
            }
            else
            {
                for (int dr = -1; dr <= 1; dr++)
                    for (int dc = -1; dc <= 1; dc++)
                        if (dr != 0 || dc != 0) Open(r + dr, c + dc);
            }
        }

        void Lose()
        {
            gameOver = true;
            timer1.Stop();
            SaveResult(false);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (mine[r, c])
                    {
                        buttons[r, c].Text = "💣";
                        buttons[r, c].BackColor = Color.IndianRed;
                    }
            MessageBox.Show("Вы подорвались!", "Сапёр");
        }

        void Win()
        {
            gameOver = true;
            timer1.Stop();
            SaveResult(true);
            MessageBox.Show("Победа! Время: " + seconds + " с", "Сапёр");
        }
    }
}