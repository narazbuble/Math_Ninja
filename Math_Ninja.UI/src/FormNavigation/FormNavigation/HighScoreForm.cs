using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MathNinja.Logika;

namespace FormNavigation
{
    /// <summary>Papan skor tertinggi (data dibaca lewat IPenyimpanan).</summary>
    public class HighScoreForm : Form
    {
        private readonly string _lokasiFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData", "LocalLow", "MathNinja", "data_skor.json");

        private ListView _daftar = null!;
        private Label _lblKosong = null!;

        public HighScoreForm()
        {
            InitializeForm();
            MuatHighScore();
        }

        private void InitializeForm()
        {
            Text = "High Scores";
            ClientSize = new Size(760, 600);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            DoubleBuffered = true;
            Font = Tema.Huruf(12f);
            BackColor = Tema.Krem;

            var kartu = new PanelBulat { Location = new Point(30, 120), Size = new Size(700, 380), WarnaGaris = Tema.Hijau, Radius = 22 };

            _daftar = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Font = Tema.Huruf(12f),
                Location = new Point(18, 18),
                Size = new Size(660, 336),
                MultiSelect = false
            };
            _daftar.Columns.Add("Rank", 80);
            _daftar.Columns.Add("Player", 240);
            _daftar.Columns.Add("Level", 120);
            _daftar.Columns.Add("Score", 100);
            _daftar.Columns.Add("Time", 110);

            _lblKosong = new Label
            {
                Text = "No scores yet.\nPlay a level to be the first on the board!",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.Huruf(14f),
                ForeColor = Tema.TeksLembut,
                BackColor = Color.White,
                Location = new Point(18, 18),
                Size = new Size(660, 336),
                Visible = false,
                UseMnemonic = false
            };

            kartu.Controls.Add(_daftar);
            kartu.Controls.Add(_lblKosong);
            Controls.Add(kartu);

            var tutup = new TombolBulat
            {
                Text = "Close",
                WarnaDasar = Tema.Hijau,
                Size = new Size(180, 46),
                Location = new Point(290, 524)
            };
            tutup.Click += (s, e) => Close();
            Controls.Add(tutup);
            AcceptButton = tutup;
            CancelButton = tutup;
        }

        private void MuatHighScore()
        {
            List<DataSkor> daftarSkor;
            try
            {
                IPenyimpanan penyimpanan = new PenyimpananJson(_lokasiFile);
                daftarSkor = penyimpanan.AmbilSemua();
            }
            catch (Exception)
            {
                daftarSkor = new List<DataSkor>();
            }

            var urut = daftarSkor
                .OrderByDescending(d => d.Skor)
                .ThenBy(d => d.WaktuPenyelesaian)
                .Take(50)
                .ToList();

            _daftar.Items.Clear();
            _lblKosong.Visible = urut.Count == 0;
            _daftar.Visible = urut.Count > 0;

            Color[] medali =
            {
                Color.FromArgb(255, 236, 160),   // emas
                Color.FromArgb(228, 232, 236),   // perak
                Color.FromArgb(240, 208, 176)    // perunggu
            };

            for (int i = 0; i < urut.Count; i++)
            {
                DataSkor d = urut[i];
                int menit = (int)(d.WaktuPenyelesaian / 60);
                int detik = (int)(d.WaktuPenyelesaian % 60);

                var item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(d.NamaPemain);
                item.SubItems.Add(d.Level);
                item.SubItems.Add(d.Skor.ToString());
                item.SubItems.Add($"{menit}:{detik:00}");
                item.ForeColor = Tema.Teks;
                if (i < 3) item.BackColor = medali[i];
                _daftar.Items.Add(item);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.GambarLatar(g, ClientRectangle);

            Tema.GambarBuahHias(g, "watermelon_2.png", 40, 14, 90);
            Tema.GambarBuahHias(g, "orange.png", 630, 18, 84);

            using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var sb = new SolidBrush(Tema.HijauGelap))
                g.DrawString("High Scores", Tema.Huruf(32f, FontStyle.Bold), sb, new RectangleF(0, 18, ClientSize.Width, 56), fmt);
            using (var sb = new SolidBrush(Tema.TeksLembut))
                g.DrawString("Highest score first. A faster time wins a tie.", Tema.Huruf(12f), sb,
                    new RectangleF(0, 72, ClientSize.Width, 28), fmt);

            base.OnPaint(e);
        }
    }
}