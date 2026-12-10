using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using MathNinja.Logika;

namespace FormNavigation
{
    public class MainForm : Form
    {
        private Button startGameButton = null!;
        private Button highScoreButton = null!;
        private Button petunjukButton = null!;
        private Button exitButton = null!;
        private TextBox namaPemainTextBox = null!;
        private ComboBox levelComboBox = null!;
        private readonly PemutarMusik _pemutarMusik = new PemutarMusik();

        public MainForm()
        {
            InitializeForm();
            InitializeControls();

            Shown += (s, e) => PutarMusikMenu();
        }

        private void InitializeForm()
        {
            this.Text = "Main Menu";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeControls()
        {
            startGameButton = new Button
            {
                Text = "Start Game",
                Location = new Point(150, 150),
                Size = new Size(100, 30)
            };
            startGameButton.Click += StartGameButton_Click;
            this.Controls.Add(startGameButton);

            highScoreButton = new Button
            {
                Text = "High Score",
                Location = new Point(150, 190),
                Size = new Size(100, 30)
            };
            highScoreButton.Click += HighScoreButton_Click;
            this.Controls.Add(highScoreButton);

            petunjukButton = new Button
            {
                Text = "Petunjuk",
                Location = new Point(150, 230),
                Size = new Size(100, 30)
            };
            petunjukButton.Click += PetunjukButton_Click;
            this.Controls.Add(petunjukButton);

            exitButton = new Button
            {
                Text = "Exit",
                Location = new Point(150, 270),
                Size = new Size(100, 30)
            };
            exitButton.Click += ExitButton_Click;
            this.Controls.Add(exitButton);

            namaPemainTextBox = new TextBox
            {
                Location = new Point(100, 50),
                Size = new Size(200, 30)
            };
            this.Controls.Add(namaPemainTextBox);

            levelComboBox = new ComboBox
            {
                Location = new Point(100, 100),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            
            levelComboBox.Items.AddRange(new object[]
            {
                Level.Easy,
                Level.Medium,
                Level.Hard
            });
            levelComboBox.SelectedIndex = 0;
            this.Controls.Add(levelComboBox);
        }

        private void StartGameButton_Click(object? sender, EventArgs e)
        {
            string nama = namaPemainTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(nama))
            {
                MessageBox.Show("Masukkan nama pemain terlebih dahulu!");
                namaPemainTextBox.Focus();
                return;
            }

                Level level = (Level)levelComboBox.SelectedItem!;

                _pemutarMusik.Hentikan();
                GameForm gameForm = new GameForm(nama, level);

                gameForm.FormClosed += (s, args) =>
                {
                    this.Show();
                    PutarMusikMenu();
                };

                gameForm.Show();
                this.Hide();
        }

        private void HighScoreButton_Click(object? sender, EventArgs e)
        {
            using HighScoreForm highScoreForm = new HighScoreForm();
            highScoreForm.ShowDialog();
        }

        private void ExitButton_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PetunjukButton_Click(object? sender, EventArgs e)
        {
            using PetunjukForm petunjukForm = new PetunjukForm();
            petunjukForm.ShowDialog();
        }

        private void PutarMusikMenu()
        {
            string lokasiMusik = Path.Combine(
                AppContext.BaseDirectory,
                "Assets",
                "Audio",
                "Music",
                "menu.mp3"
            );

            if (File.Exists(lokasiMusik))
                _pemutarMusik.Putar(lokasiMusik);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _pemutarMusik.Dispose();
            base.OnFormClosed(e);
        }
    }
}