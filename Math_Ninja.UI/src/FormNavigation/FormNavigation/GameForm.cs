using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using MathNinja.Logika;

namespace FormNavigation
{
    /// <summary>
    /// UILevel: layar game. Form ini HANYA menggambar dan menangkap input (K7).
    /// Aturan slicing ada di ObjekPotong, aturan benar/salah ada di Soal (polimorfisme: SoalPecahan / SoalBangunDatar),
    /// teks clue dan deteksi ilustrasi ada di ClueGeometri.
    /// </summary>
    public class GameForm : Form
    {
        private const int PoinPerSoal = 10;

        /// <summary>Minimal rasio jawaban benar di Phase 1 untuk mendapat Clue (0.5 = separuh; 0 = selalu dapat).</summary>
        private const double RasioBenarUntukClue = 0.5;

        private const int TinggiHeader = 70;
        private const int TinggiBawahFase1 = 108;
        private const int TinggiBawahFase2 = 164;
        private const int LebarClue = 120;
        private const int TinggiClue = 50;
        private const int MarginClue = 16;
        private const int DurasiAnimasi = 1900;

        private enum ModeBawah { Potong, Pilihan, Teks }

        // ---- data permainan ----
        private readonly string _namaPemain;
        private readonly Level _level;
        private readonly IReadOnlyList<Soal> _daftarSoal;
        private readonly IPenyimpanan _penyimpanan;
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private readonly PemutarMusik _pemutarMusik = new PemutarMusik();
        private int _indeksSoal;
        private int _skor;
        private int _benarTotal;
        private int _benarFase1;
        private readonly int _totalFase1;
        private bool _soalSudahDijawab;
        private bool _clueDidapat;

        // ---- aset buah ----
        private readonly Random _random = new Random();
        private Image? _gambarBuah;
        private string _namaBuah = "";
        private readonly string[] _daftarBuah =
        {
            "apple.png", "mangosteen.png", "orange.png", "peach.png",
            "tomato.png", "watermelon_1.png", "watermelon_2.png"
        };

        // ---- state Phase 1 (slicing) ----
        private ObjekPotong? _objek;
        private readonly HashSet<int> _bagianTerpilih = new();
        private Point? _tebasanAwal;
        private Point _tebasanSekarang;

        // ---- state animasi clue ----
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly Stopwatch _animSw = new Stopwatch();
        private bool _animasiAktif;
        private PointF _targetClue;

        // ---- layout ----
        private int _areaAtas;
        private ModeBawah _modeBawah = ModeBawah.Potong;
        private Action? _ulangOverlay;

        // ---- kontrol ----
        private PanelGambar _header = null!;
        private TombolBulat _btnMenu = null!;
        private PanelGambar _kanvas = null!;
        private PanelBulat _kartuSoal = null!;
        private Label _lblSoal = null!;
        private TombolBulat _btnClue = null!;
        private PanelGambar _bawah = null!;
        private Label _lblPesan = null!;
        private TextBox _txtJawaban = null!;
        private readonly RadioButton[] pilihanJawaban = new RadioButton[4];
        private TombolBulat _btnCek = null!;
        private TombolBulat _btnUlangi = null!;

        // kartu hasil (overlay) -- menggantikan label umpan balik yang dulu terpotong
        private PanelBulat _overlay = null!;
        private Label _ovJudul = null!;
        private Panel _ovBody = null!;
        private Label _ovTeks = null!;
        private readonly TombolBulat[] _ovTombol = new TombolBulat[2];
        private readonly Action?[] _ovAksi = new Action?[2];

        private bool FaseSatu => _indeksSoal < _daftarSoal.Count && _daftarSoal[_indeksSoal] is SoalPecahan;

        // Constructor tanpa parameter supaya pemanggilan lama (new GameForm()) tetap jalan
        public GameForm() : this("Player", Level.Easy)
        {
        }

        public GameForm(string namaPemain, Level level)
        {
            _namaPemain = string.IsNullOrWhiteSpace(namaPemain) ? "Player" : namaPemain.Trim();
            _level = level;

            string folderData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "AppData", "LocalLow", "MathNinja");
            _penyimpanan = new PenyimpananJson(Path.Combine(folderData, "data_skor.json"));

            // Phase 1: soal pecahan, lalu Phase 2: soal bangun datar
            var daftarSoal = new List<Soal>();
            daftarSoal.AddRange(DataSoalPecahan.AmbilPerLevel(level));
            daftarSoal.AddRange(DataSoalBangunDatar.AmbilPerLevel(level));
            _daftarSoal = daftarSoal;

            int jumlahFase1 = 0;
            foreach (Soal s in daftarSoal)
                if (s is SoalPecahan) jumlahFase1++;
            _totalFase1 = jumlahFase1;

            InitializeForm();
            InitializeControls();

            _timer.Tick += AnimTick;

            // Soal dimulai setelah form tampil, supaya ukuran kanvas sudah final
            Shown += (s, e) =>
            {
                string lokasiMusik = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio", "Music", "gameplay.mp3");
                if (File.Exists(lokasiMusik)) _pemutarMusik.Putar(lokasiMusik);

                _stopwatch.Start();
                MulaiSoal(0);
            };
        }

        private void InitializeForm()
        {
            Text = "Math Ninja";
            ClientSize = new Size(1200, 680);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Font = Tema.Huruf(12f);
            BackColor = Tema.Krem;
            DoubleBuffered = true;
        }

        private void InitializeControls()
        {
            // ---------- header: menu, fase, info, progress ----------
            _header = new PanelGambar { Dock = DockStyle.Top, Height = TinggiHeader };
            _header.Paint += Header_Paint;

            _btnMenu = new TombolBulat
            {
                Text = "← Menu",
                Location = new Point(14, 14),
                Size = new Size(104, 40),
                WarnaDasar = Tema.Kuning,
                WarnaTeks = Tema.Teks,
                Radius = 12,
                Font = Tema.Huruf(12f, FontStyle.Bold)
            };
            _btnMenu.Click += BtnMenu_Click;
            _header.Controls.Add(_btnMenu);

            // ---------- panel bawah: pesan, pilihan jawaban, tombol ----------
            _bawah = new PanelGambar { Dock = DockStyle.Bottom, Height = TinggiBawahFase1, BackColor = Tema.Krem };
            _bawah.Paint += (s, e) =>
            {
                using var pena = new Pen(Tema.HijauMuda, 3f);
                e.Graphics.DrawLine(pena, 0, 1, _bawah.Width, 1);
            };
            _bawah.Resize += (s, e) => AturBawah();

            _lblPesan = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.Huruf(12f),
                ForeColor = Tema.Teks,
                BackColor = Tema.Krem,
                UseMnemonic = false
            };

            _txtJawaban = new TextBox { Font = Tema.Huruf(14f), Visible = false, TextAlign = HorizontalAlignment.Center };

            for (int i = 0; i < 4; i++)
            {
                var rb = new RadioButton
                {
                    Appearance = Appearance.Button,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = Tema.Huruf(13f, FontStyle.Bold),
                    BackColor = Color.White,
                    ForeColor = Tema.Teks,
                    Cursor = Cursors.Hand,
                    UseMnemonic = false,
                    Visible = false
                };
                rb.FlatAppearance.BorderColor = Tema.Hijau;
                rb.FlatAppearance.BorderSize = 2;
                rb.FlatAppearance.CheckedBackColor = Tema.HijauMuda;
                rb.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 248, 226);
                pilihanJawaban[i] = rb;
                _bawah.Controls.Add(rb);
            }

            _btnCek = new TombolBulat { Text = "Check Answer", WarnaDasar = Tema.Hijau };
            _btnUlangi = new TombolBulat
            {
                Text = "Reset Cuts",
                WarnaDasar = Tema.Kuning,
                WarnaTeks = Tema.Teks
            };
            _btnCek.Click += BtnCek_Click;
            _btnUlangi.Click += BtnUlangi_Click;

            _bawah.Controls.AddRange(new Control[] { _lblPesan, _txtJawaban, _btnCek, _btnUlangi });

            // ---------- kanvas: kartu soal, tombol clue, kartu hasil ----------
            _kanvas = new PanelGambar { Dock = DockStyle.Fill };
            _kanvas.Paint += Kanvas_Paint;
            _kanvas.MouseDown += Kanvas_MouseDown;
            _kanvas.MouseMove += Kanvas_MouseMove;
            _kanvas.MouseUp += Kanvas_MouseUp;
            _kanvas.Resize += Kanvas_Resize;

            _kartuSoal = new PanelBulat { Radius = 22, WarnaGaris = Tema.Hijau };
            _lblSoal = new Label
            {
                AutoSize = false,
                BackColor = Color.White,
                ForeColor = Tema.Teks,
                Font = Tema.Huruf(15f, FontStyle.Bold),
                UseMnemonic = false
            };
            _kartuSoal.Controls.Add(_lblSoal);

            _btnClue = new TombolBulat
            {
                Text = "? Clue",
                Size = new Size(LebarClue, TinggiClue),
                WarnaDasar = Tema.Kuning,
                WarnaTeks = Tema.Teks,
                Visible = false
            };
            _btnClue.Click += BtnClue_Click;

            _overlay = new PanelBulat { Visible = false, Radius = 26, WarnaIsi = Color.White, WarnaGaris = Tema.Hijau };
            _ovJudul = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Tema.Huruf(19f, FontStyle.Bold),
                BackColor = Color.White,
                UseMnemonic = false
            };
            _ovBody = new Panel { BackColor = Color.White, AutoScroll = true };
            _ovTeks = new Label
            {
                AutoSize = false,
                BackColor = Color.White,
                ForeColor = Tema.Teks,
                Font = Tema.Huruf(13.5f),
                UseMnemonic = false
            };
            _ovBody.Controls.Add(_ovTeks);
            _overlay.Controls.Add(_ovJudul);
            _overlay.Controls.Add(_ovBody);
            for (int i = 0; i < _ovTombol.Length; i++)
            {
                int idx = i;
                var tb = new TombolBulat { Visible = false };
                tb.Click += (s, e) => _ovAksi[idx]?.Invoke();
                _ovTombol[i] = tb;
                _overlay.Controls.Add(tb);
            }

            _kanvas.Controls.Add(_kartuSoal);
            _kanvas.Controls.Add(_btnClue);
            _kanvas.Controls.Add(_overlay);

            Controls.Add(_header);
            Controls.Add(_bawah);
            Controls.Add(_kanvas);
            _kanvas.BringToFront();   // kontrol Fill harus paling depan agar mengisi sisa ruang
        }

        // =====================================================================
        //  ALUR SOAL
        // =====================================================================
        private void MulaiSoal(int indeks)
        {
            if (_daftarSoal.Count == 0)
            {
                _lblSoal.Text = "There are no questions for this level yet.";
                AturKanvas();
                return;
            }

            _indeksSoal = indeks;
            _soalSudahDijawab = false;
            _bagianTerpilih.Clear();
            _txtJawaban.Clear();
            SembunyikanOverlay();

            Soal soal = _daftarSoal[indeks];
            _lblSoal.Text = soal.Teks;

            if (soal is SoalPecahan)
            {
                _modeBawah = ModeBawah.Potong;
                PilihBuahAcak();
                SetPesan("Swipe through the centre of the fruit, or start from the centre and swipe outwards.");
            }
            else if (soal is SoalBangunDatar sb)
            {
                _modeBawah = ModeBawah.Pilihan;
                _objek = null;
                for (int i = 0; i < pilihanJawaban.Length; i++)
                {
                    RadioButton rb = pilihanJawaban[i];
                    rb.AutoCheck = true;
                    rb.Checked = false;
                    rb.Text = i < sb.PilihanJawaban.Length ? sb.PilihanJawaban[i] : "";
                    rb.BackColor = Color.White;
                    rb.ForeColor = Tema.Teks;
                    rb.FlatAppearance.CheckedBackColor = Tema.HijauMuda;
                    rb.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 248, 226);
                }
                SetPesan("Choose A, B, C or D, then press Check Answer.");
            }
            else
            {
                _modeBawah = ModeBawah.Teks;
                _objek = null;
                SetPesan("Type your answer, then press Check Answer.");
            }

            bool potong = _modeBawah == ModeBawah.Potong;
            _bawah.Height = potong ? TinggiBawahFase1 : TinggiBawahFase2;
            foreach (RadioButton rb in pilihanJawaban) rb.Visible = _modeBawah == ModeBawah.Pilihan;
            _txtJawaban.Visible = _modeBawah == ModeBawah.Teks;
            _btnUlangi.Visible = potong;
            _btnUlangi.Enabled = true;
            _btnCek.Enabled = true;
            _btnClue.Visible = !potong && _clueDidapat;
            _btnClue.Enabled = true;

            PerformLayout();
            AturBawah();
            AturKanvas();
            if (soal is SoalPecahan sp) SiapkanObjekPotong(sp);

            _header.Invalidate();
            _kanvas.Invalidate();
        }

        private void PilihBuahAcak()
        {
            string baru;
            do
            {
                baru = _daftarBuah[_random.Next(_daftarBuah.Length)];
            } while (baru == _namaBuah && _daftarBuah.Length > 1);

            _namaBuah = baru;
            _gambarBuah = Tema.GambarBuah(baru);   // di-cache oleh Tema, jangan di-Dispose
        }

        private void SiapkanObjekPotong(SoalPecahan soal)
        {
            int w = _kanvas.ClientSize.Width;
            int h = _kanvas.ClientSize.Height;
            double areaTinggi = Math.Max(120, h - _areaAtas - 14);
            double jariJari = Math.Max(50, Math.Min(w - 60, areaTinggi) / 2.0 - 12);
            var pusat = new Titik(w / 2.0, _areaAtas + areaTinggi / 2.0);
            _objek = new ObjekPotong(pusat, jariJari, soal.Penyebut);
        }

        // ---------- layout ----------
        private void AturBawah()
        {
            if (_bawah == null) return;
            int w = _bawah.ClientSize.Width;
            _lblPesan.SetBounds(24, 6, Math.Max(100, w - 48), 44);

            switch (_modeBawah)
            {
                case ModeBawah.Potong:
                {
                    int total = 200 + 16 + 170;
                    int x0 = (w - total) / 2;
                    _btnCek.SetBounds(x0, 56, 200, 44);
                    _btnUlangi.SetBounds(x0 + 216, 56, 170, 44);
                    break;
                }
                case ModeBawah.Pilihan:
                {
                    int margin = 40, jarak = 14;
                    int lebar = Math.Max(80, (w - margin * 2 - jarak * 3) / 4);
                    for (int i = 0; i < pilihanJawaban.Length; i++)
                        pilihanJawaban[i].SetBounds(margin + i * (lebar + jarak), 54, lebar, 48);
                    _btnCek.SetBounds((w - 200) / 2, 112, 200, 44);
                    break;
                }
                default:
                {
                    _txtJawaban.SetBounds((w - 300) / 2, 58, 300, 36);
                    _btnCek.SetBounds((w - 200) / 2, 108, 200, 44);
                    break;
                }
            }
        }

        private void AturKanvas()
        {
            if (_kanvas == null || _kanvas.ClientSize.Width < 100) return;

            int w = _kanvas.ClientSize.Width;
            int h = _kanvas.ClientSize.Height;
            int lebarKartu = Math.Min(w - 60, 980);
            int lebarTeks = lebarKartu - 44;
            string teks = string.IsNullOrEmpty(_lblSoal.Text) ? " " : _lblSoal.Text;

            // Teks soal selalu muat: font mengecil bila soal cerita panjang
            float ukuran = 15f;
            int tinggiTeks;
            while (true)
            {
                _lblSoal.Font = Tema.Huruf(ukuran, FontStyle.Bold);
                tinggiTeks = TextRenderer.MeasureText(teks, _lblSoal.Font, new Size(lebarTeks, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 6;
                if (tinggiTeks <= 150 || ukuran <= 12f) break;
                ukuran -= 1f;
            }

            int tinggiKartu = tinggiTeks + 36;
            _kartuSoal.SetBounds((w - lebarKartu) / 2, 12, lebarKartu, tinggiKartu);
            _lblSoal.SetBounds(22, 14, lebarTeks, tinggiTeks);
            _areaAtas = 12 + tinggiKartu + 10;

            _btnClue.Location = LokasiClue(w, h);
            if (_overlay.Visible) _ulangOverlay?.Invoke();
        }

        private static Point LokasiClue(int lebarKanvas, int tinggiKanvas) =>
            new Point(lebarKanvas - MarginClue - LebarClue, tinggiKanvas - MarginClue - TinggiClue);

        private void SetPesan(string teks, Color? warna = null)
        {
            _lblPesan.ForeColor = warna ?? Tema.Teks;
            _lblPesan.Text = teks;
        }

        // =====================================================================
        //  TOMBOL
        // =====================================================================
        private void BtnCek_Click(object? sender, EventArgs e)
        {
            if (_soalSudahDijawab || _animasiAktif || _overlay.Visible || _daftarSoal.Count == 0) return;

            Soal soal = _daftarSoal[_indeksSoal];
            string jawaban;
            string tampilanJawaban;

            if (soal is SoalPecahan && _objek != null)
            {
                if (!_objek.SudahSamaBesar())
                {
                    SetPesan(_objek.BuatUmpanBalik(), Tema.Salah);
                    return;
                }
                if (_bagianTerpilih.Count == 0)
                {
                    SetPesan("Tap the part(s) of the fruit that the question asks for first.", Tema.Salah);
                    return;
                }
                jawaban = $"{_bagianTerpilih.Count}/{_objek.JumlahBagianTarget}";
                tampilanJawaban = jawaban;
            }
            else if (soal is SoalBangunDatar sb)
            {
                int terpilih = -1;
                for (int i = 0; i < pilihanJawaban.Length; i++)
                {
                    if (pilihanJawaban[i].Checked) { terpilih = i; break; }
                }
                if (terpilih < 0)
                {
                    SetPesan("Choose one of the answers first.", Tema.Salah);
                    return;
                }
                jawaban = ((char)('A' + terpilih)).ToString();
                tampilanJawaban = terpilih < sb.PilihanJawaban.Length ? sb.PilihanJawaban[terpilih] : jawaban;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_txtJawaban.Text))
                {
                    SetPesan("Your answer is empty. Type it first!", Tema.Salah);
                    return;
                }
                jawaban = _txtJawaban.Text.Trim();
                tampilanJawaban = jawaban;
            }

            bool benar = soal.CekJawaban(jawaban);
            _soalSudahDijawab = true;
            if (benar)
            {
                _skor += PoinPerSoal;
                _benarTotal++;
                if (soal is SoalPecahan) _benarFase1++;
            }

            _btnCek.Enabled = false;
            _btnUlangi.Enabled = false;
            _btnClue.Enabled = false;

            if (soal is SoalBangunDatar sbd) WarnaiPilihan(IndeksJawabanBenar(sbd), jawaban[0] - 'A');

            TampilkanKartuRumus(soal, tampilanJawaban, benar);

            _header.Invalidate();
            _kanvas.Invalidate();
        }

        private void BtnUlangi_Click(object? sender, EventArgs e)
        {
            if (_soalSudahDijawab || _objek == null || _animasiAktif || _overlay.Visible) return;
            _objek.Ulangi();
            _bagianTerpilih.Clear();
            SetPesan("Cuts cleared. Slice the fruit again!");
            _kanvas.Invalidate();
        }

        private void BtnClue_Click(object? sender, EventArgs e)
        {
            if (_animasiAktif || _overlay.Visible || FaseSatu || _soalSudahDijawab) return;
            Soal soal = _daftarSoal[_indeksSoal];
            TampilOverlay("Clue", Tema.KuningGelap, ClueGeometri.Buat(soal.Teks),
                ("Got it!", Tema.Hijau, Color.White, new Action(() => SembunyikanOverlay())));
        }

        private void BtnMenu_Click(object? sender, EventArgs e)
        {
            if (_animasiAktif) return;
            var jawab = MessageBox.Show("Leave this level? Your progress will be lost.", "Math Ninja",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (jawab == DialogResult.Yes) Close();
        }

        private void LanjutSetelahJawab()
        {
            SembunyikanOverlay();
            int berikut = _indeksSoal + 1;

            if (berikut >= _daftarSoal.Count)
            {
                TampilkanLayarHasil();
                return;
            }

            bool dariFase1 = _daftarSoal[_indeksSoal] is SoalPecahan;
            bool keFase2 = _daftarSoal[berikut] is not SoalPecahan;
            if (dariFase1 && keFase2) TransisiKePhase2(berikut);
            else MulaiSoal(berikut);
        }

        // =====================================================================
        //  KARTU HASIL (overlay) -- penjelasan tidak pernah terpotong
        //  Sasaran event OnObjekTerpotong / OnLevelSelesai dari SesiPermainan (K6) nanti.
        // =====================================================================
        private void TampilkanKartuRumus(Soal soal, string tampilanJawaban, bool benar)
        {
            string benarTeks = soal is SoalBangunDatar sb
                ? sb.PilihanJawaban[IndeksJawabanBenar(sb)]
                : soal.Jawaban;

            string pembahasan = (soal.Pembahasan ?? "").Replace(" Step ", "\nStep ").Trim();

            string isi = benar
                ? pembahasan
                : $"Your answer: {tampilanJawaban}\nCorrect answer: {benarTeks}\n\n{pembahasan}";

            bool terakhir = _indeksSoal + 1 >= _daftarSoal.Count;
            string judul = benar ? $"Correct!  +{PoinPerSoal} points" : "Not quite. Let's learn from it!";

            TampilOverlay(judul, benar ? Tema.Benar : Tema.Salah, isi,
                (terakhir ? "See Results" : "Next", Tema.Hijau, Color.White, new Action(() => LanjutSetelahJawab())));

            SetPesan(benar ? "Great job!" : "Read the explanation, then press Next.",
                benar ? Tema.Benar : Tema.Salah);
        }

        private static int IndeksJawabanBenar(SoalBangunDatar soal)
        {
            for (int i = 0; i < 4; i++)
            {
                if (soal.CekJawaban(((char)('A' + i)).ToString())) return i;
            }
            return 0;
        }

        private void WarnaiPilihan(int indeksBenar, int indeksDipilih)
        {
            for (int i = 0; i < pilihanJawaban.Length; i++)
            {
                RadioButton rb = pilihanJawaban[i];
                rb.AutoCheck = false;   // jawaban sudah dikunci

                Color? warna = i == indeksBenar ? Tema.Benar
                             : i == indeksDipilih ? Tema.Salah
                             : (Color?)null;
                if (warna == null) continue;

                rb.BackColor = warna.Value;
                rb.ForeColor = Color.White;
                rb.FlatAppearance.CheckedBackColor = warna.Value;
                rb.FlatAppearance.MouseOverBackColor = warna.Value;
            }
        }

        private void TampilOverlay(string judul, Color warnaJudul, string isi,
            params (string Teks, Color Warna, Color WarnaTeks, Action Aksi)[] tombol)
        {
            _ulangOverlay = () => TampilOverlay(judul, warnaJudul, isi, tombol);

            int cw = _kanvas.ClientSize.Width;
            int ch = _kanvas.ClientSize.Height;
            const int pad = 26, tinggiJudul = 44, tinggiTombol = 48, jarak = 12;

            int lebar = Math.Min(cw - 40, 680);
            int lebarBody = lebar - pad * 2 - 6;
            int lebarTeks = lebarBody - SystemInformation.VerticalScrollBarWidth - 4;

            string teks = isi.Replace("\r\n", "\n").Replace("\n", "\r\n");
            _ovTeks.Text = teks;
            int tinggiTeks = TextRenderer.MeasureText(teks, _ovTeks.Font, new Size(lebarTeks, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 10;

            int chrome = pad + tinggiJudul + 8 + jarak + tinggiTombol + pad + 8;
            int maksBody = Math.Max(70, ch - 24 - chrome);
            int tinggiBody = Math.Min(tinggiTeks, maksBody);   // bila lebih panjang, area ini bisa di-scroll
            int tinggi = chrome + tinggiBody;

            _overlay.SetBounds((cw - lebar) / 2, Math.Max(8, (ch - tinggi) / 2), lebar, tinggi);
            _ovJudul.Text = judul;
            _ovJudul.ForeColor = warnaJudul;
            _ovJudul.SetBounds(pad, pad, lebar - pad * 2 - 6, tinggiJudul);
            _ovBody.SetBounds(pad, pad + tinggiJudul + 8, lebarBody, tinggiBody);
            _ovTeks.SetBounds(0, 0, lebarTeks, tinggiTeks);
            _ovBody.AutoScrollPosition = new Point(0, 0);

            int n = Math.Min(tombol.Length, _ovTombol.Length);
            const int lebarT = 200, gap = 14;
            int total = n * lebarT + Math.Max(0, n - 1) * gap;
            int x0 = (lebar - 6 - total) / 2;
            int yT = pad + tinggiJudul + 8 + tinggiBody + jarak;

            for (int i = 0; i < _ovTombol.Length; i++)
            {
                if (i < n)
                {
                    TombolBulat tb = _ovTombol[i];
                    tb.Text = tombol[i].Teks;
                    tb.WarnaDasar = tombol[i].Warna;
                    tb.WarnaTeks = tombol[i].WarnaTeks;
                    tb.SetBounds(x0 + i * (lebarT + gap), yT, lebarT, tinggiTombol);
                    tb.Visible = true;
                    tb.Invalidate();
                    _ovAksi[i] = tombol[i].Aksi;
                }
                else
                {
                    _ovTombol[i].Visible = false;
                    _ovAksi[i] = null;
                }
            }

            _overlay.Visible = true;
            _overlay.BringToFront();
            _overlay.Invalidate();
        }

        private void SembunyikanOverlay()
        {
            _ulangOverlay = null;
            if (_overlay != null) _overlay.Visible = false;
        }

        // =====================================================================
        //  TRANSISI PHASE 1 -> PHASE 2 (tombol Clue keluar dari buah, terbang ke pojok)
        // =====================================================================
        private void TransisiKePhase2(int soalBerikut)
        {
            int perlu = (int)Math.Ceiling(RasioBenarUntukClue * _totalFase1);
            bool dapatClue = _benarFase1 >= perlu;

            if (dapatClue && _objek != null)
            {
                _soalBerikut = soalBerikut;
                MulaiAnimasiClue();
                return;
            }

            MulaiSoal(soalBerikut);
            TampilOverlay("Phase 1 complete!", Tema.HijauGelap,
                $"You got {_benarFase1} of {_totalFase1} fraction questions right.\n\n" +
                $"You needed at least {perlu} correct to earn a Clue, so there is no Clue this time. " +
                "You can still solve Phase 2. Good luck!",
                ("Start Phase 2", Tema.Hijau, Color.White, new Action(() => SembunyikanOverlay())));
        }

        private int _soalBerikut;

        private void MulaiAnimasiClue()
        {
            // Posisi akhir = pojok kanan bawah kanvas Phase 2 (tinggi kanvas diprediksi dari tinggi panel bawah Phase 2)
            int lebarKanvas = ClientSize.Width;
            int tinggiKanvasFase2 = ClientSize.Height - TinggiHeader - TinggiBawahFase2;
            Point lokasi = LokasiClue(lebarKanvas, tinggiKanvasFase2);
            _targetClue = new PointF(lokasi.X + LebarClue / 2f, lokasi.Y + TinggiClue / 2f);

            _btnCek.Enabled = false;
            _btnUlangi.Enabled = false;
            SetPesan("You earned a Clue!", Tema.KuningGelap);

            _animasiAktif = true;
            _animSw.Restart();
            _timer.Start();
            _kanvas.Invalidate();
        }

        private void AnimTick(object? sender, EventArgs e)
        {
            if (!_animasiAktif)
            {
                _timer.Stop();
                return;
            }

            if (_animSw.ElapsedMilliseconds >= DurasiAnimasi)
            {
                SelesaiAnimasi();
                return;
            }
            _kanvas.Invalidate();
        }

        private void SelesaiAnimasi()
        {
            _timer.Stop();
            _animSw.Stop();
            _animasiAktif = false;
            _clueDidapat = true;

            MulaiSoal(_soalBerikut);
            TampilOverlay("Clue unlocked!", Tema.KuningGelap,
                "Great slicing! You earned a Clue for Phase 2.\n\n" +
                "Tap the yellow Clue button in the bottom-right corner whenever you need a hint. " +
                "It never costs any points.",
                ("Start Phase 2", Tema.Hijau, Color.White, new Action(() => SembunyikanOverlay())));
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t);

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        private static float EaseInOut(float t) =>
            t < 0.5f ? 2f * t * t : 1f - (float)Math.Pow(-2f * t + 2f, 2) / 2f;

        private void HitungPosisiToken(long ms, PointF pusatBuah, float jariJari, out PointF posisi, out float skala)
        {
            var puncak = new PointF(pusatBuah.X, pusatBuah.Y - jariJari * 0.35f);

            if (ms < 500)
            {
                float t = ms / 500f;
                skala = Math.Max(0.05f, EaseOutBack(t));
                posisi = new PointF(pusatBuah.X, pusatBuah.Y - jariJari * 0.35f * EaseOut(t));
            }
            else if (ms < 1100)
            {
                skala = 1f;
                float goyang = (float)Math.Sin((ms - 500) / 600.0 * Math.PI * 2) * 6f;
                posisi = new PointF(puncak.X, puncak.Y + goyang);
            }
            else
            {
                float t = Math.Min(1f, (ms - 1100) / 800f);
                float k = EaseInOut(t);
                var kontrol = new PointF((puncak.X + _targetClue.X) / 2f, Math.Min(puncak.Y, _targetClue.Y) - 140f);
                float a = (1 - k) * (1 - k), b = 2 * (1 - k) * k, c = k * k;
                skala = 1f;
                posisi = new PointF(
                    a * puncak.X + b * kontrol.X + c * _targetClue.X,
                    a * puncak.Y + b * kontrol.Y + c * _targetClue.Y);
            }
        }

        private void GambarAnimasiClue(Graphics g)
        {
            if (_objek == null) return;

            long ms = _animSw.ElapsedMilliseconds;
            var pusat = new PointF((float)_objek.Pusat.X, (float)_objek.Pusat.Y);
            float jari = (float)_objek.JariJari;

            // percikan bintang saat tombol muncul
            if (ms < 900)
            {
                float t = ms / 900f;
                for (int i = 0; i < 10; i++)
                {
                    double sudut = i * 36.0 * Math.PI / 180.0 + 0.3;
                    float jarak = jari * 0.2f + 120f * EaseOut(t);
                    float px = pusat.X + (float)Math.Cos(sudut) * jarak;
                    float py = pusat.Y - jari * 0.1f + (float)Math.Sin(sudut) * jarak;
                    float ukuran = 8f * (1f - t) + 2f;
                    int alfa = (int)(255 * (1f - t));
                    Color warna = i % 2 == 0 ? Color.FromArgb(alfa, Tema.Kuning) : Color.FromArgb(alfa, 255, 255, 255);
                    using var sb = new SolidBrush(warna);
                    g.FillEllipse(sb, px - ukuran, py - ukuran, ukuran * 2, ukuran * 2);
                }
            }

            HitungPosisiToken(ms, pusat, jari, out PointF posisi, out float skala);

            // jejak lembut saat terbang
            if (ms > 1100)
            {
                for (int i = 1; i <= 5; i++)
                {
                    HitungPosisiToken(Math.Max(1100, ms - i * 45), pusat, jari, out PointF lama, out _);
                    int alfa = 60 - i * 10;
                    using var sb = new SolidBrush(Color.FromArgb(Math.Max(10, alfa), Tema.Kuning));
                    float rad = 18 - i * 2;
                    g.FillEllipse(sb, lama.X - rad, lama.Y - rad, rad * 2, rad * 2);
                }
            }

            GambarToken(g, posisi, skala);

            // keterangan di atas tombol
            if (ms > 200 && ms < 1500)
            {
                float alfaTeks = ms < 500 ? (ms - 200) / 300f : ms > 1100 ? (1500 - ms) / 400f : 1f;
                int alfa = (int)(255 * Math.Clamp(alfaTeks, 0f, 1f));
                using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                var kotak = new RectangleF(pusat.X - 200, pusat.Y - jari * 0.35f - 78, 400, 36);
                var kotakBayang = kotak;
                kotakBayang.Offset(2, 2);
                using var sbBayang = new SolidBrush(Color.FromArgb(alfa, 255, 255, 255));
                using var sbTeks = new SolidBrush(Color.FromArgb(alfa, Tema.HijauGelap));
                g.DrawString("Clue unlocked!", Tema.Huruf(20f, FontStyle.Bold), sbBayang, kotakBayang, fmt);
                g.DrawString("Clue unlocked!", Tema.Huruf(20f, FontStyle.Bold), sbTeks, kotak, fmt);
            }
        }

        private static void GambarToken(Graphics g, PointF pusat, float skala)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(pusat.X, pusat.Y);
            g.ScaleTransform(skala, skala);

            var kotak = new RectangleF(-LebarClue / 2f, -TinggiClue / 2f, LebarClue, TinggiClue - 5);
            var bawah = kotak;
            bawah.Offset(0, 4);

            using (var jalur = Tema.KotakBulat(bawah, 14))
            using (var sb = new SolidBrush(Tema.Ubah(Tema.Kuning, -60)))
                g.FillPath(sb, jalur);

            using (var jalur = Tema.KotakBulat(kotak, 14))
            using (var sikat = new LinearGradientBrush(kotak, Tema.Ubah(Tema.Kuning, 28), Tema.Kuning, 90f))
                g.FillPath(sikat, jalur);

            using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var sbTeks = new SolidBrush(Tema.Teks))
                g.DrawString("? Clue", Tema.Huruf(14f, FontStyle.Bold), sbTeks, kotak, fmt);

            g.Restore(state);
        }

        // =====================================================================
        //  LAYAR HASIL
        // =====================================================================
        private void TampilkanLayarHasil()
        {
            _stopwatch.Stop();
            double waktu = _stopwatch.Elapsed.TotalSeconds;

            string catatan = "";
            try
            {
                _penyimpanan.Simpan(new DataSkor(_namaPemain, _level.ToString(), _skor, waktu));
            }
            catch (Exception)
            {
                catatan = "\n\n(Your score could not be saved on this computer.)";
            }

            int maks = _daftarSoal.Count * PoinPerSoal;
            double persen = maks == 0 ? 0 : (double)_skor / maks;
            string bintang = persen >= 0.8 ? "★★★" : persen >= 0.5 ? "★★☆" : "★☆☆";
            int menit = (int)(waktu / 60);
            int detik = (int)(waktu % 60);

            _btnClue.Visible = false;
            _btnCek.Enabled = false;
            _btnUlangi.Enabled = false;
            SetPesan("Level complete!", Tema.Benar);

            string isi =
                $"Player: {_namaPemain}\n" +
                $"Level: {_level}\n" +
                $"Score: {_skor} / {maks}\n" +
                $"Correct answers: {_benarTotal} of {_daftarSoal.Count}\n" +
                $"Time: {menit}:{detik:00}" + catatan;

            TampilOverlay($"Level complete!  {bintang}", Tema.HijauGelap, isi,
                ("Back to Menu", Tema.Hijau, Color.White, new Action(() => Close())),
                ("High Scores", Tema.Kuning, Tema.Teks, new Action(() =>
                {
                    using var hs = new HighScoreForm();
                    hs.ShowDialog(this);
                })));
        }

        // =====================================================================
        //  KANVAS: input mouse
        // =====================================================================
        private void Kanvas_Resize(object? sender, EventArgs e)
        {
            AturKanvas();

            // Buah dihitung ulang mengikuti ukuran kanvas; potongan direset
            if (_objek != null && !_soalSudahDijawab && !_animasiAktif && _indeksSoal < _daftarSoal.Count
                && _daftarSoal[_indeksSoal] is SoalPecahan sp)
            {
                SiapkanObjekPotong(sp);
                _bagianTerpilih.Clear();
            }
            _kanvas.Invalidate();
        }

        private bool InputTerkunci => _soalSudahDijawab || _animasiAktif || _overlay.Visible;

        private void Kanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _objek == null || InputTerkunci) return;
            _tebasanAwal = e.Location;
            _tebasanSekarang = e.Location;
        }

        private void Kanvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_tebasanAwal == null) return;
            _tebasanSekarang = e.Location;
            _kanvas.Invalidate();
        }

        private void Kanvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (_tebasanAwal == null) return;
            Point awal = _tebasanAwal.Value;
            Point akhir = e.Location;
            _tebasanAwal = null;

            if (_objek == null || InputTerkunci)
            {
                _kanvas.Invalidate();
                return;
            }

            double dx = akhir.X - awal.X, dy = akhir.Y - awal.Y;
            if (Math.Sqrt(dx * dx + dy * dy) < 6)
            {
                PilihBagian(akhir);   // hanya klik: pilih/batalkan bagian
            }
            else
            {
                HasilTebasan hasil = _objek.TambahTebasan(new Titik(awal.X, awal.Y), new Titik(akhir.X, akhir.Y));
                switch (hasil)
                {
                    case HasilTebasan.TerlaluPendek:
                        SetPesan("That swipe was too short. Swipe a little longer!");
                        break;
                    case HasilTebasan.TidakLewatPusat:
                        SetPesan("Swipe through the centre of the fruit, or start from the centre.");
                        break;
                    case HasilTebasan.Duplikat:
                        SetPesan("There is already a cut there. Try another spot.");
                        break;
                    default:
                        _bagianTerpilih.Clear();
                        SetPesan(_objek.SudahSamaBesar()
                            ? _objek.BuatUmpanBalik() + " Now tap the part(s) the question asks for, then press Check Answer."
                            : _objek.BuatUmpanBalik());
                        break;
                }
            }
            _kanvas.Invalidate();
        }

        private void PilihBagian(Point klik)
        {
            if (_objek == null) return;
            if (!_objek.SudahSamaBesar())
            {
                SetPesan("Slice the fruit into equal parts first.");
                return;
            }

            int indeks = _objek.CariIndeksBagian(new Titik(klik.X, klik.Y));
            if (indeks < 0) return;
            if (!_bagianTerpilih.Add(indeks)) _bagianTerpilih.Remove(indeks);
        }

        // =====================================================================
        //  GAMBAR
        // =====================================================================
        private void Header_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = _header.ClientRectangle;
            if (r.Width < 50) return;

            using (var sikat = new LinearGradientBrush(r, Tema.HijauGelap, Tema.Ubah(Tema.HijauGelap, 26), 0f))
                g.FillRectangle(sikat, r);

            // pil fase
            bool fase1 = FaseSatu;
            string teksFase = fase1 ? "PHASE 1 · FRACTION CHALLENGE" : "PHASE 2 · GEOMETRY CHALLENGE";
            Font fontFase = Tema.Huruf(11.5f, FontStyle.Bold);
            SizeF ukuranFase = g.MeasureString(teksFase, fontFase);
            var pil = new RectangleF(132, 16, ukuranFase.Width + 30, 32);
            using (var jalur = Tema.KotakBulat(pil, 16))
            using (var sb = new SolidBrush(fase1 ? Tema.Hijau : Tema.Semangka))
                g.FillPath(sb, jalur);
            using (var tengah = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString(teksFase, fontFase, Brushes.White, pil, tengah);

            // info kanan
            using (var kanan = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near })
            using (var sbLembut = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                g.DrawString($"{_namaPemain} · {_level} · Score {_skor}", Tema.Huruf(12f, FontStyle.Bold),
                    Brushes.White, new RectangleF(0, 10, r.Width - 18, 24), kanan);
                g.DrawString($"Question {Math.Min(_indeksSoal + 1, Math.Max(1, _daftarSoal.Count))} of {_daftarSoal.Count}",
                    Tema.Huruf(10.5f), sbLembut, new RectangleF(0, 32, r.Width - 18, 22), kanan);
            }

            // progress bar (garis putih = batas Phase 1 dan Phase 2)
            if (_daftarSoal.Count > 0)
            {
                float x0 = 14, lebar = r.Width - 28, y = r.Height - 15, tinggi = 8;
                float selesai = _indeksSoal + (_soalSudahDijawab ? 1 : 0);
                float isi = lebar * Math.Min(1f, selesai / _daftarSoal.Count);

                using (var jalur = Tema.KotakBulat(new RectangleF(x0, y, lebar, tinggi), 4))
                using (var sb = new SolidBrush(Color.FromArgb(70, 255, 255, 255)))
                    g.FillPath(sb, jalur);

                if (isi > 6)
                {
                    using var jalur = Tema.KotakBulat(new RectangleF(x0, y, isi, tinggi), 4);
                    using var sb = new SolidBrush(Tema.Kuning);
                    g.FillPath(sb, jalur);
                }

                if (_totalFase1 > 0 && _totalFase1 < _daftarSoal.Count)
                {
                    float xb = x0 + lebar * _totalFase1 / _daftarSoal.Count;
                    using var pena = new Pen(Color.White, 2f);
                    g.DrawLine(pena, xb, y - 3, xb, y + tinggi + 3);
                }
            }
        }

        private void Kanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Tema.GambarLatar(g, _kanvas.ClientRectangle);

            if (_indeksSoal < _daftarSoal.Count)
            {
                if (_objek != null) GambarBuah(g);
                else if (_daftarSoal[_indeksSoal] is SoalBangunDatar sb) GambarIlustrasi(g, sb);
            }

            if (_animasiAktif) GambarAnimasiClue(g);

            // Clue belum didapat: tampilkan label terkunci di pojok yang sama
            if (!_animasiAktif && !FaseSatu && !_clueDidapat && _daftarSoal.Count > 0)
            {
                Point p = LokasiClue(_kanvas.ClientSize.Width, _kanvas.ClientSize.Height);
                var kotak = new RectangleF(p.X, p.Y + 4, LebarClue, TinggiClue - 8);
                using (var jalur = Tema.KotakBulat(kotak, 14))
                using (var sb = new SolidBrush(Color.FromArgb(200, 214, 220, 214)))
                    g.FillPath(sb, jalur);
                using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var teks = new SolidBrush(Color.FromArgb(120, 130, 122));
                g.DrawString("Clue locked", Tema.Huruf(11f, FontStyle.Bold), teks, kotak, fmt);
            }
        }

        private void GambarBuah(Graphics g)
        {
            if (_objek == null) return;

            Titik pusat = _objek.Pusat;
            float r = (float)_objek.JariJari;
            var kotak = new RectangleF((float)pusat.X - r, (float)pusat.Y - r, 2 * r, 2 * r);

            // bayangan dan piring
            using (var sb = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                g.FillEllipse(sb, kotak.X + 6, kotak.Y + 14, kotak.Width, kotak.Height);
            using (var sb = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                g.FillEllipse(sb, kotak.X - 10, kotak.Y - 10, kotak.Width + 20, kotak.Height + 20);

            // buah (dipotong membulat)
            if (_gambarBuah != null)
            {
                GraphicsState state = g.Save();
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddEllipse(kotak);
                    g.SetClip(jalur);
                    float pembesar = 1.50f;
                    var kotakBuah = new RectangleF(
                        kotak.X - kotak.Width * (pembesar - 1) / 2,
                        kotak.Y - kotak.Height * (pembesar - 1) / 2,
                        kotak.Width * pembesar,
                        kotak.Height * pembesar);
                    kotakBuah.Offset(0f, -10f);
                    g.DrawImage(_gambarBuah, kotakBuah);
                }
                g.Restore(state);
            }
            else
            {
                using var isi = new SolidBrush(Color.FromArgb(255, 183, 77));
                g.FillEllipse(isi, kotak);
            }

            // bagian terpilih (sudut dari logika, searah jarum jam seperti GDI+)
            IReadOnlyList<double> sudut = _objek.SudutPotongan;
            if (sudut.Count >= 2 && _bagianTerpilih.Count > 0)
            {
                IReadOnlyList<double> ukuran = _objek.UkuranBagian();
                using var pilih = new SolidBrush(Color.FromArgb(150, 72, 190, 90));
                using var garisPilih = new Pen(Color.FromArgb(230, 255, 255, 255), 3f);
                foreach (int i in _bagianTerpilih)
                {
                    if (i >= sudut.Count || i >= ukuran.Count) continue;
                    g.FillPie(pilih, kotak.X, kotak.Y, kotak.Width, kotak.Height, (float)sudut[i], (float)ukuran[i]);
                    g.DrawPie(garisPilih, kotak.X, kotak.Y, kotak.Width, kotak.Height, (float)sudut[i], (float)ukuran[i]);
                }
            }

            // garis potongan: putih tebal + cokelat tipis supaya terlihat jelas di buah apa pun
            using (var putih = new Pen(Color.FromArgb(235, 255, 255, 255), 7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var cokelat = new Pen(Color.FromArgb(150, 90, 40, 10), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                foreach (double s in sudut)
                {
                    double rad = s * Math.PI / 180.0;
                    float ux = (float)(pusat.X + r * Math.Cos(rad));
                    float uy = (float)(pusat.Y + r * Math.Sin(rad));
                    g.DrawLine(putih, (float)pusat.X, (float)pusat.Y, ux, uy);
                    g.DrawLine(cokelat, (float)pusat.X, (float)pusat.Y, ux, uy);
                }
            }

            using (var cincin = new Pen(Color.FromArgb(130, 90, 40, 10), 3f))
                g.DrawEllipse(cincin, kotak);

            // jejak tebasan yang sedang digerakkan
            if (_tebasanAwal != null)
            {
                using var cahaya = new Pen(Color.FromArgb(90, 255, 255, 255), 14f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                using var jejak = new Pen(Color.FromArgb(235, 230, 70, 84), 5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(cahaya, _tebasanAwal.Value, _tebasanSekarang);
                g.DrawLine(jejak, _tebasanAwal.Value, _tebasanSekarang);
            }

            // lencana pecahan yang sedang dipilih
            if (_objek.SudahSamaBesar())
            {
                var lencana = new RectangleF(18, _areaAtas + 4, 118, 48);
                using (var jalur = Tema.KotakBulat(lencana, 16))
                using (var isi = new SolidBrush(Color.White))
                using (var garis = new Pen(Tema.Semangka, 3f))
                {
                    g.FillPath(isi, jalur);
                    g.DrawPath(garis, jalur);
                }
                using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var sbTeks = new SolidBrush(Tema.Semangka);
                g.DrawString($"{_bagianTerpilih.Count}/{_objek.JumlahBagianTarget}", Tema.Huruf(20f, FontStyle.Bold), sbTeks, lencana, fmt);
            }
        }

        /// <summary>Phase 2: ilustrasi bangun datar sesuai soal (menggantikan kanvas kuning yang kosong).</summary>
        private void GambarIlustrasi(Graphics g, SoalBangunDatar soal)
        {
            (BentukIlustrasi bentuk, YangDitanya tanya) = ClueGeometri.Analisis(soal.Teks);

            int w = _kanvas.ClientSize.Width;
            int h = _kanvas.ClientSize.Height;
            float atas = _areaAtas + 4;
            float tinggiArea = h - atas - 14 - 0f;
            if (tinggiArea < 140) return;

            float lebar = Math.Min(w - 280, 560);
            float tinggi = Math.Min(tinggiArea, 290);
            var kartu = new RectangleF((w - lebar) / 2f, atas + (tinggiArea - tinggi) / 2f, lebar, tinggi);

            // buah hiasan di kiri dan kanan
            if (kartu.X - 124 >= 0)
                Tema.GambarBuahHias(g, _daftarBuah[(_indeksSoal * 2) % _daftarBuah.Length], kartu.X - 124, kartu.Bottom - 112);
            if (kartu.Right + 28 + 96 <= w)
                Tema.GambarBuahHias(g, _daftarBuah[(_indeksSoal * 2 + 3) % _daftarBuah.Length], kartu.Right + 28, kartu.Bottom - 112);

            // kartu putih
            using (var jalur = Tema.KotakBulat(new RectangleF(kartu.X, kartu.Y + 5, kartu.Width, kartu.Height), 28))
            using (var sb = new SolidBrush(Color.FromArgb(34, 0, 0, 0)))
                g.FillPath(sb, jalur);
            using (var jalur = Tema.KotakBulat(kartu, 28))
            using (var isi = new SolidBrush(Color.White))
            using (var garis = new Pen(Tema.HijauMuda, 3f))
            {
                g.FillPath(isi, jalur);
                g.DrawPath(garis, jalur);
            }

            // keterangan
            string keterangan = tanya == YangDitanya.Luas ? "Find the AREA (the space inside the shape)"
                              : tanya == YangDitanya.Keliling ? "Find the PERIMETER (the distance around the shape)"
                              : "Find the MISSING LENGTH";
            using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var sb = new SolidBrush(Tema.TeksLembut))
                g.DrawString(keterangan, Tema.Huruf(12.5f, FontStyle.Bold), sb,
                    new RectangleF(kartu.X + 10, kartu.Bottom - 50, kartu.Width - 20, 38), fmt);

            // bentuk
            var area = new RectangleF(kartu.X + 30, kartu.Y + 20, kartu.Width - 60, kartu.Height - 20 - 58);
            float cx = area.X + area.Width / 2f;
            float cy = area.Y + area.Height / 2f;

            using var jalurBentuk = new GraphicsPath();
            RectangleF kotakBentuk;

            if (bentuk == BentukIlustrasi.Segitiga)
            {
                float alas = Math.Min(area.Width * 0.6f, area.Height * 0.9f / 0.8f);
                float tinggiS = alas * 0.8f;
                kotakBentuk = new RectangleF(cx - alas / 2f, cy - tinggiS / 2f, alas, tinggiS);
                jalurBentuk.AddPolygon(new[]
                {
                    new PointF(kotakBentuk.Left, kotakBentuk.Bottom),
                    new PointF(kotakBentuk.Right, kotakBentuk.Bottom),
                    new PointF(cx, kotakBentuk.Top)
                });
            }
            else if (bentuk == BentukIlustrasi.PersegiPanjang)
            {
                float lebarR = Math.Min(area.Width * 0.7f, area.Height * 0.9f / 0.55f);
                float tinggiR = lebarR * 0.55f;
                kotakBentuk = new RectangleF(cx - lebarR / 2f, cy - tinggiR / 2f, lebarR, tinggiR);
                jalurBentuk.AddRectangle(kotakBentuk);
            }
            else
            {
                float sisi = Math.Min(area.Height * 0.9f, area.Width * 0.5f);
                kotakBentuk = new RectangleF(cx - sisi / 2f, cy - sisi / 2f, sisi, sisi);
                jalurBentuk.AddRectangle(kotakBentuk);
            }

            // isi: kotak-kotak kecil untuk Luas, warna lembut untuk lainnya
            if (tanya == YangDitanya.Luas)
            {
                using var hatch = new HatchBrush(HatchStyle.LargeGrid, Color.FromArgb(150, Tema.Hijau), Color.FromArgb(255, 226, 244, 214));
                g.FillPath(hatch, jalurBentuk);
            }
            else
            {
                using var polos = new SolidBrush(Color.FromArgb(255, 226, 244, 214));
                g.FillPath(polos, jalurBentuk);
            }

            // garis tepi: tebal kuning untuk Keliling
            if (tanya == YangDitanya.Keliling)
            {
                using var tebal = new Pen(Tema.Kuning, 10f) { LineJoin = LineJoin.Round };
                using var tipis = new Pen(Tema.Hijau, 3f) { LineJoin = LineJoin.Round, DashStyle = DashStyle.Dash };
                g.DrawPath(tebal, jalurBentuk);
                g.DrawPath(tipis, jalurBentuk);
            }
            else
            {
                using var tepi = new Pen(Tema.Hijau, 4f) { LineJoin = LineJoin.Round };
                g.DrawPath(tepi, jalurBentuk);
            }

            // tanda tanya
            string label = tanya == YangDitanya.Luas ? "Area = ?"
                         : tanya == YangDitanya.Keliling ? "Perimeter = ?"
                         : "?";
            PointF posisiLabel = bentuk == BentukIlustrasi.Segitiga
                ? new PointF(cx, kotakBentuk.Bottom - kotakBentuk.Height * 0.28f)
                : new PointF(cx, cy);
            if (tanya == YangDitanya.PanjangSisi) posisiLabel = new PointF(cx, kotakBentuk.Bottom);

            Font fontLabel = Tema.Huruf(tanya == YangDitanya.PanjangSisi ? 20f : 15f, FontStyle.Bold);
            SizeF ukuranLabel = g.MeasureString(label, fontLabel);
            float lebarPil = Math.Max(ukuranLabel.Width + 22, 44);
            var pil = new RectangleF(posisiLabel.X - lebarPil / 2f, posisiLabel.Y - 18, lebarPil, 36);
            using (var jalur = Tema.KotakBulat(pil, 18))
            using (var isi = new SolidBrush(Color.White))
            using (var garis = new Pen(Tema.Semangka, 3f))
            {
                g.FillPath(isi, jalur);
                g.DrawPath(garis, jalur);
            }
            using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var sb = new SolidBrush(Tema.Semangka))
                g.DrawString(label, fontLabel, sb, pil, fmt);
        }

        // =====================================================================
        //  SAMBUNGAN EVENT KE SesiPermainan (aktifkan setelah kontrak event dari Rayza jelas)
        //
        //  Di constructor (setelah InitializeControls):
        //      _sesi.OnObjekTerpotong += Sesi_OnObjekTerpotong;   // -> TampilkanKartuRumus(...)
        //      _sesi.OnLevelSelesai   += Sesi_OnLevelSelesai;     // -> TampilkanLayarHasil()
        //
        //  Wajib berhenti berlangganan saat form ditutup (lihat OnFormClosed di bawah):
        //      _sesi.OnObjekTerpotong -= Sesi_OnObjekTerpotong;
        //      _sesi.OnLevelSelesai   -= Sesi_OnLevelSelesai;
        // =====================================================================

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            _pemutarMusik.Dispose();
            // _gambarBuah milik cache Tema: tidak di-Dispose di sini

            base.OnFormClosed(e);
        }
    }
}