using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MathNinja.Logika;

namespace FormNavigation
{
    /// <summary>Layar utama: penjelasan singkat cara main, input nickname, pilih level, lalu mulai.</summary>
    public class MainForm : Form
    {
        private TombolBulat _btnMulai = null!;
        private TombolBulat _btnPetunjuk = null!;
        private TombolBulat _btnSkor = null!;
        private TombolBulat _btnKeluar = null!;
        private TextBox _txtNama = null!;
        private Label _lblTips = null!;
        private Label _lblDeskripsiLevel = null!;
        private readonly RadioButton[] _pilihanLevel = new RadioButton[3];
        private readonly PemutarMusik _pemutarMusik = new PemutarMusik();

        /// <summary>Kartu "cara kerja": lingkaran bernomor, judul, dan penjelasan singkat.</summary>
        private sealed class KartuLangkah : PanelBulat
        {
            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Angka { get; set; } = "";
            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Judul { get; set; } = "";
            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Fase { get; set; } = "";
            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Isi { get; set; } = "";
            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color Warna { get; set; } = Tema.Hijau;

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var sb = new SolidBrush(Warna))
                    g.FillEllipse(sb, 18, 16, 40, 40);
                using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(Angka, Tema.Huruf(17f, FontStyle.Bold), Brushes.White, new RectangleF(18, 16, 40, 40), fmt);
                }

                using (var sb = new SolidBrush(Tema.Teks))
                    g.DrawString(Judul, Tema.Huruf(15f, FontStyle.Bold), sb, 68, 14);
                using (var sb = new SolidBrush(Warna))
                    g.DrawString(Fase, Tema.Huruf(10.5f, FontStyle.Bold), sb, 69, 38);

                using var fmtIsi = new StringFormat();
                using var sbIsi = new SolidBrush(Tema.TeksLembut);
                g.DrawString(Isi, Tema.Huruf(11f), sbIsi, new RectangleF(20, 70, Width - 44, Height - 80), fmtIsi);
            }
        }

        public MainForm()
        {
            InitializeForm();
            InitializeControls();

            Shown += (s, e) =>
            {
                PutarMusikMenu();
                _txtNama.Focus();
            };
        }

        private void InitializeForm()
        {
            Text = "Math Ninja";
            ClientSize = new Size(1000, 690);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            Font = Tema.Huruf(12f);
            BackColor = Tema.Krem;
        }

        private void InitializeControls()
        {
            // ---------- tiga kartu "cara kerja" ----------
            string[] angka = { "1", "2", "3" };
            string[] judul = { "Slice!", "Earn a Clue", "Solve!" };
            string[] fase = { "PHASE 1 · FRACTION CHALLENGE", "FROM PHASE 1 TO PHASE 2", "PHASE 2 · GEOMETRY CHALLENGE" };
            string[] isi =
            {
                "Swipe through a fruit to cut it into equal parts, then tap the parts the question asks for.",
                "Answer enough Phase 1 questions correctly and a Clue button pops out of the fruit!",
                "Solve shape problems about area and perimeter. Tap your Clue if you get stuck."
            };
            Color[] warna = { Tema.Hijau, Tema.KuningGelap, Tema.Semangka };

            for (int i = 0; i < 3; i++)
            {
                Controls.Add(new KartuLangkah
                {
                    Angka = angka[i],
                    Judul = judul[i],
                    Fase = fase[i],
                    Isi = isi[i],
                    Warna = warna[i],
                    Location = new Point(45 + i * 310, 140),
                    Size = new Size(290, 156),
                    WarnaGaris = Tema.HijauMuda
                });
            }

            // ---------- kartu pengaturan: nickname + level ----------
            var kartuSetup = new PanelBulat
            {
                Location = new Point(45, 312),
                Size = new Size(910, 196),
                WarnaGaris = Tema.Hijau,
                Radius = 22
            };

            kartuSetup.Controls.Add(new Label
            {
                Text = "1. Type a nickname",
                Font = Tema.Huruf(13f, FontStyle.Bold),
                ForeColor = Tema.Teks,
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(28, 18)
            });

            _txtNama = new TextBox
            {
                Font = Tema.Huruf(15f),
                Location = new Point(28, 52),
                Width = 300,
                MaxLength = 16,
                PlaceholderText = "e.g. FruitNinja"
            };
            _txtNama.TextChanged += (s, e) => ResetTips();
            kartuSetup.Controls.Add(_txtNama);

            _lblTips = new Label
            {
                AutoSize = false,
                Location = new Point(28, 94),
                Size = new Size(320, 56),
                Font = Tema.Huruf(10.5f),
                ForeColor = Tema.TeksLembut,
                BackColor = Color.White,
                UseMnemonic = false
            };
            kartuSetup.Controls.Add(_lblTips);
            ResetTips();

            kartuSetup.Controls.Add(new Label
            {
                Text = "2. Choose a level",
                Font = Tema.Huruf(13f, FontStyle.Bold),
                ForeColor = Tema.Teks,
                BackColor = Color.White,
                AutoSize = true,
                Location = new Point(380, 18)
            });

            Level[] daftarLevel = { Level.Easy, Level.Medium, Level.Hard };
            string[] gaya = { "Direct questions", "Short stories", "Long stories" };

            for (int i = 0; i < 3; i++)
            {
                var rb = new RadioButton
                {
                    Appearance = Appearance.Button,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = $"{daftarLevel[i]}\n{gaya[i]}",
                    Tag = daftarLevel[i],
                    Font = Tema.Huruf(12f, FontStyle.Bold),
                    BackColor = Color.White,
                    ForeColor = Tema.Teks,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false,
                    Location = new Point(380 + i * 172, 52),
                    Size = new Size(160, 68),
                    Checked = i == 0
                };
                rb.FlatAppearance.BorderColor = Tema.Hijau;
                rb.FlatAppearance.BorderSize = 2;
                rb.FlatAppearance.CheckedBackColor = Tema.Hijau;
                rb.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 248, 226);
                rb.CheckedChanged += (s, e) => LevelBerubah();
                _pilihanLevel[i] = rb;
                kartuSetup.Controls.Add(rb);
            }

            _lblDeskripsiLevel = new Label
            {
                AutoSize = false,
                Location = new Point(380, 132),
                Size = new Size(500, 52),
                Font = Tema.Huruf(11f),
                ForeColor = Tema.TeksLembut,
                BackColor = Color.White,
                UseMnemonic = false
            };
            kartuSetup.Controls.Add(_lblDeskripsiLevel);
            Controls.Add(kartuSetup);
            LevelBerubah();

            // ---------- tombol ----------
            _btnMulai = new TombolBulat
            {
                Text = "Start Game",
                Font = Tema.Huruf(22f, FontStyle.Bold),
                WarnaDasar = Tema.Semangka,
                Radius = 24,
                Size = new Size(360, 66),
                Location = new Point(320, 524)
            };
            _btnMulai.Click += StartGameButton_Click;

            _btnPetunjuk = new TombolBulat
            {
                Text = "How to Play",
                WarnaDasar = Tema.Kuning,
                WarnaTeks = Tema.Teks,
                Font = Tema.Huruf(13f, FontStyle.Bold),
                Size = new Size(170, 46),
                Location = new Point(254, 608)
            };
            _btnPetunjuk.Click += PetunjukButton_Click;

            _btnSkor = new TombolBulat
            {
                Text = "High Scores",
                WarnaDasar = Tema.Kuning,
                WarnaTeks = Tema.Teks,
                Font = Tema.Huruf(13f, FontStyle.Bold),
                Size = new Size(170, 46),
                Location = new Point(440, 608)
            };
            _btnSkor.Click += HighScoreButton_Click;

            _btnKeluar = new TombolBulat
            {
                Text = "Exit",
                WarnaDasar = Color.FromArgb(120, 140, 126),
                Font = Tema.Huruf(13f, FontStyle.Bold),
                Size = new Size(120, 46),
                Location = new Point(626, 608)
            };
            _btnKeluar.Click += ExitButton_Click;

            Controls.AddRange(new Control[] { _btnMulai, _btnPetunjuk, _btnSkor, _btnKeluar });
            AcceptButton = _btnMulai;
        }

        private void ResetTips()
        {
            _lblTips.ForeColor = Tema.TeksLembut;
            _lblTips.Text = "This name is shown on the High Scores board. Please use a nickname, not your real name.";
        }

        private Level LevelTerpilih()
        {
            foreach (RadioButton rb in _pilihanLevel)
            {
                if (rb != null && rb.Checked && rb.Tag is Level l) return l;
            }
            return Level.Easy;
        }

        private void LevelBerubah()
        {
            if (_lblDeskripsiLevel == null) return;

            foreach (RadioButton rb in _pilihanLevel)
            {
                if (rb == null) continue;
                rb.ForeColor = rb.Checked ? Color.White : Tema.Teks;
            }

            Level level = LevelTerpilih();
            int pecahan = DataSoalPecahan.AmbilPerLevel(level).Count();
            int geometri = DataSoalBangunDatar.AmbilPerLevel(level).Count();
            string gaya = level == Level.Easy ? "Questions are short and direct."
                        : level == Level.Medium ? "Questions are short stories."
                        : "Questions are long stories. Read carefully!";

            _lblDeskripsiLevel.Text =
                $"{pecahan + geometri} questions: {pecahan} fractions (Phase 1) + {geometri} shapes (Phase 2).\n{gaya}";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.GambarLatar(g, ClientRectangle);

            // buah hias di sudut-sudut
            Tema.GambarBuahHias(g, "peach.png", 90, 26, 92);
            Tema.GambarBuahHias(g, "mangosteen.png", 820, 26, 92);
            Tema.GambarBuahHias(g, "watermelon_1.png", 6, 540, 150);
            Tema.GambarBuahHias(g, "apple.png", 836, 556, 120);
            Tema.GambarBuahHias(g, "orange.png", 160, 600, 70);
            Tema.GambarBuahHias(g, "tomato.png", 770, 610, 64);

            // judul dengan garis tepi putih
            using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                var kotak = new RectangleF(0, 12, ClientSize.Width, 72);
                Font fontJudul = Tema.Huruf(46f, FontStyle.Bold);
                using (var putih = new SolidBrush(Color.White))
                {
                    for (int dx = -3; dx <= 3; dx += 3)
                        for (int dy = -3; dy <= 3; dy += 3)
                        {
                            var geser = kotak;
                            geser.Offset(dx, dy + 2);
                            g.DrawString("MATH NINJA", fontJudul, putih, geser, fmt);
                        }
                }
                using var sb = new SolidBrush(Tema.HijauGelap);
                g.DrawString("MATH NINJA", fontJudul, sb, kotak, fmt);

                using var sbSub = new SolidBrush(Tema.TeksLembut);
                g.DrawString("Slice the fruit. Solve the maths!", Tema.Huruf(15f), sbSub,
                    new RectangleF(0, 86, ClientSize.Width, 30), fmt);
            }

            // pil "How it works"
            var pil = new RectangleF(ClientSize.Width / 2f - 70, 116, 140, 22);
            using (var jalur = Tema.KotakBulat(pil, 11))
            using (var sb = new SolidBrush(Tema.Hijau))
                g.FillPath(sb, jalur);
            using (var fmt2 = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("HOW IT WORKS", Tema.Huruf(9.5f, FontStyle.Bold), Brushes.White, pil, fmt2);

            base.OnPaint(e);
        }

        private void StartGameButton_Click(object? sender, EventArgs e)
        {
            string nama = _txtNama.Text.Trim();
            if (string.IsNullOrWhiteSpace(nama))
            {
                _lblTips.ForeColor = Tema.Salah;
                _lblTips.Text = "Please type a nickname first!";
                _txtNama.Focus();
                return;
            }

            Level level = LevelTerpilih();

            _pemutarMusik.Hentikan();
            var gameForm = new GameForm(nama, level);
            gameForm.FormClosed += (s, args) =>
            {
                Show();
                PutarMusikMenu();
            };

            gameForm.Show();
            Hide();
        }

        private void HighScoreButton_Click(object? sender, EventArgs e)
        {
            using var highScoreForm = new HighScoreForm();
            highScoreForm.ShowDialog(this);
        }

        private void PetunjukButton_Click(object? sender, EventArgs e)
        {
            using var petunjukForm = new PetunjukForm();
            petunjukForm.ShowDialog(this);
        }

        private void ExitButton_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void PutarMusikMenu()
        {
            string lokasiMusik = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio", "Music", "menu.mp3");
            if (File.Exists(lokasiMusik)) _pemutarMusik.Putar(lokasiMusik);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _pemutarMusik.Dispose();
            base.OnFormClosed(e);
        }
    }
}