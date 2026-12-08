using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MathNinja.Logika;

namespace FormNavigation
{
    /// <summary>
    /// UILevel: layar game. Form ini HANYA menggambar dan menangkap input (K7).
    /// Aturan slicing ada di ObjekPotong, aturan benar/salah ada di Soal (polimorfisme: SoalPecahan / SoalCerita).
    /// </summary>
    public class GameForm : Form
    {
        private const int PoinPerSoal = 10;

        // ---- data permainan ----
        private readonly string _namaPemain;
        private readonly Level _level;
        private readonly IReadOnlyList<Soal> _daftarSoal;
        private int _indeksSoal;
        private int _skor;
        private bool _soalSudahDijawab;

        // ---- state Phase 1 (slicing) ----
        private ObjekPotong? _objek;
        private readonly HashSet<int> _bagianTerpilih = new();
        private Point? _tebasanAwal;
        private Point _tebasanSekarang;

        // ---- kontrol ----
        private Panel _panelAtas = null!;
        private Panel _panelBawah = null!;
        private Label _lblInfo = null!;
        private Label _lblSoal = null!;
        private Label _lblUmpanBalik = null!;
        private TextBox _txtJawaban = null!;
        private Button _btnCek = null!;
        private Button _btnUlangi = null!;
        private Button _btnLanjut = null!;
        private Button backButton = null!;
        private KanvasGame _kanvas = null!;

        /// <summary>Panel dengan double buffering supaya gambar tebasan tidak berkedip.</summary>
        private sealed class KanvasGame : Panel
        {
            public KanvasGame()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }

        // Constructor tanpa parameter supaya MainForm yang lama (new GameForm()) tetap jalan
        public GameForm() : this("Pemain", Level.Easy)
        {
        }

        public GameForm(string namaPemain, Level level)
        {
            _namaPemain = string.IsNullOrWhiteSpace(namaPemain) ? "Pemain" : namaPemain.Trim();
            _level = level;
            // TODO: gabungkan dengan soal bangun datar (Rizqy) dan soal cerita Hard (Rayza) bila sudah ada.
            _daftarSoal = DataSoalPecahan.AmbilPerLevel(level);

            InitializeForm();
            InitializeControls();

            // Soal dimulai setelah form tampil, supaya ukuran kanvas sudah final
            Shown += (s, e) => MulaiSoal(0);
        }

        private void InitializeForm()
        {
            Text = "Math Ninja - Game Level";
            ClientSize = new Size(1280, 680);           // muat di layar 1366 x 768
            MinimumSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 14f);            // teks isi minimal 14 pt
            BackColor = Color.FromArgb(250, 247, 240);
        }

        private void InitializeControls()
        {
            // ---------- panel atas: kembali, info, teks soal ----------
            _panelAtas = new Panel { Dock = DockStyle.Top, Height = 130 };

            backButton = new Button { Text = "Kembali", Location = new Point(10, 10), Size = new Size(130, 44) };
            backButton.Click += BackButton_Click;

            _lblInfo = new Label { AutoSize = true, Location = new Point(160, 18) };

            _lblSoal = new Label
            {
                Location = new Point(10, 68),
                Size = new Size(1250, 56),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 56, 100)
            };
            _panelAtas.Controls.AddRange(new Control[] { backButton, _lblInfo, _lblSoal });

            // ---------- panel bawah: umpan balik + tombol ----------
            _panelBawah = new Panel { Dock = DockStyle.Bottom, Height = 200, BackColor = Color.White };

            _lblUmpanBalik = new Label
            {
                Location = new Point(10, 8),
                Size = new Size(1250, 124),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            _txtJawaban = new TextBox { Location = new Point(10, 146), Width = 240, Visible = false };
            _btnCek = new Button { Text = "Cek Jawaban", Location = new Point(270, 140), Size = new Size(190, 46) };
            _btnUlangi = new Button { Text = "Ulangi", Location = new Point(480, 140), Size = new Size(130, 46) };
            _btnLanjut = new Button { Text = "Lanjut", Location = new Point(630, 140), Size = new Size(150, 46), Enabled = false };

            _btnCek.Click += BtnCek_Click;
            _btnUlangi.Click += BtnUlangi_Click;
            _btnLanjut.Click += BtnLanjut_Click;
            _panelBawah.Controls.AddRange(new Control[] { _lblUmpanBalik, _txtJawaban, _btnCek, _btnUlangi, _btnLanjut });

            // ---------- kanvas game ----------
            _kanvas = new KanvasGame { Dock = DockStyle.Fill, BackColor = Color.FromArgb(255, 248, 225) };
            _kanvas.Paint += Kanvas_Paint;
            _kanvas.MouseDown += Kanvas_MouseDown;
            _kanvas.MouseMove += Kanvas_MouseMove;
            _kanvas.MouseUp += Kanvas_MouseUp;
            _kanvas.Resize += Kanvas_Resize;

            Controls.Add(_panelAtas);
            Controls.Add(_panelBawah);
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
                _lblSoal.Text = "Belum ada soal untuk level ini.";
                return;
            }

            _indeksSoal = indeks;
            _soalSudahDijawab = false;
            _bagianTerpilih.Clear();
            _txtJawaban.Clear();

            Soal soal = _daftarSoal[indeks];
            _lblSoal.Text = soal.Teks;
            _lblUmpanBalik.ForeColor = Color.Black;

            // Polimorfisme: tampilan menyesuaikan jenis soal
            if (soal is SoalPecahan sp)
            {
                SiapkanObjekPotong(sp);
                _txtJawaban.Visible = false;
                _btnUlangi.Visible = true;
                _lblUmpanBalik.Text = "Tebas lingkaran (lewat titik tengah, atau mulai dari titik tengah), lalu klik bagian yang diminta soal.";
            }
            else
            {
                _objek = null;
                _txtJawaban.Visible = true;
                _btnUlangi.Visible = false;
                _lblUmpanBalik.Text = "Hitung jawabannya, tulis di kolom, lalu tekan Cek Jawaban.";
                _txtJawaban.Focus();
            }

            _btnCek.Enabled = true;
            _btnLanjut.Enabled = false;
            _btnLanjut.Text = indeks + 1 < _daftarSoal.Count ? "Lanjut" : "Selesai";
            PerbaruiInfo();
            _kanvas.Invalidate();
        }

        private void SiapkanObjekPotong(SoalPecahan soal)
        {
            Size ukuran = _kanvas.ClientSize;
            var pusat = new Titik(ukuran.Width / 2.0, ukuran.Height / 2.0);
            double jariJari = Math.Max(60, Math.Min(ukuran.Width, ukuran.Height) / 2.0 - 30);
            _objek = new ObjekPotong(pusat, jariJari, soal.Penyebut);
        }

        private void PerbaruiInfo()
        {
            _lblInfo.Text = $"Pemain: {_namaPemain}   |   Level: {_level}   |   Soal {_indeksSoal + 1}/{_daftarSoal.Count}   |   Skor: {_skor}";
        }

        private void BtnCek_Click(object? sender, EventArgs e)
        {
            if (_soalSudahDijawab || _daftarSoal.Count == 0) return;
            Soal soal = _daftarSoal[_indeksSoal];
            string jawaban;

            if (soal is SoalPecahan && _objek != null)
            {
                if (!_objek.SudahSamaBesar())
                {
                    _lblUmpanBalik.Text = _objek.BuatUmpanBalik();
                    return;
                }
                if (_bagianTerpilih.Count == 0)
                {
                    _lblUmpanBalik.Text = "Klik bagian lingkaran yang ingin kamu tunjukkan dulu ya.";
                    return;
                }
                jawaban = $"{_bagianTerpilih.Count}/{_objek.JumlahBagianTarget}";
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_txtJawaban.Text))
                {
                    // TODO: ganti dengan InputKosongException dari Rayza bila kontraknya sudah ada
                    _lblUmpanBalik.Text = "Jawabannya masih kosong, ayo ditulis dulu.";
                    return;
                }
                jawaban = _txtJawaban.Text;
            }

            bool benar = soal.CekJawaban(jawaban);   // polimorfisme (K3)
            if (benar) _skor += PoinPerSoal;
            _soalSudahDijawab = true;

            TampilkanKartuRumus(soal, jawaban, benar);
            _btnCek.Enabled = false;
            _btnLanjut.Enabled = true;
            PerbaruiInfo();
            _kanvas.Invalidate();
        }

        private void BtnUlangi_Click(object? sender, EventArgs e)
        {
            if (_soalSudahDijawab || _objek == null) return;
            _objek.Ulangi();
            _bagianTerpilih.Clear();
            _lblUmpanBalik.ForeColor = Color.Black;
            _lblUmpanBalik.Text = "Dimulai lagi. Tebas lingkarannya!";
            _kanvas.Invalidate();
        }

        private void BtnLanjut_Click(object? sender, EventArgs e)
        {
            if (_indeksSoal + 1 < _daftarSoal.Count) MulaiSoal(_indeksSoal + 1);
            else PindahKeLayarHasil(_skor);
        }

        private void BackButton_Click(object? sender, EventArgs e)
        {
            // Gabungkan dengan BackButton_Click milikmu yang lama bila ada navigasi ke MainForm
            Close();
        }

        // =====================================================================
        //  HANDLER YANG AKAN DISAMBUNGKAN KE EVENT SesiPermainan (K6)
        //  Sekarang dipanggil langsung oleh Form. Setelah SesiPermainan (Rayza) siap,
        //  panggilan langsung diganti langganan event (lihat bagian paling bawah).
        // =====================================================================

        // Sasaran event OnObjekTerpotong: memunculkan kartu rumus / pembahasan
        private void TampilkanKartuRumus(Soal soal, string jawaban, bool benar)
        {
            _lblUmpanBalik.ForeColor = benar ? Color.FromArgb(27, 120, 55) : Color.FromArgb(160, 40, 40);
            _lblUmpanBalik.Text = soal.BuatUmpanBalik(jawaban);
        }

        // Sasaran event OnLevelSelesai: pindah ke layar hasil (skor disimpan oleh logika lewat IPenyimpanan)
        private void PindahKeLayarHasil(int skor)
        {
            MessageBox.Show($"Level selesai! {_namaPemain}, skormu: {skor}.", "Math Ninja",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            // TODO: buka HighScoreForm / layar hasil (UIHasil) di sini
            Close();
        }

        // =====================================================================
        //  KANVAS: input mouse dan gambar
        // =====================================================================
        private void Kanvas_Resize(object? sender, EventArgs e)
        {
            // Lingkaran dihitung ulang mengikuti ukuran kanvas; potongan direset
            if (_objek != null && !_soalSudahDijawab && _indeksSoal < _daftarSoal.Count
                && _daftarSoal[_indeksSoal] is SoalPecahan sp)
            {
                SiapkanObjekPotong(sp);
                _bagianTerpilih.Clear();
                _kanvas.Invalidate();
            }
        }

        private void Kanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _objek == null || _soalSudahDijawab) return;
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

            if (_objek == null || _soalSudahDijawab)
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
                _lblUmpanBalik.ForeColor = Color.Black;
                _lblUmpanBalik.Text = hasil switch
                {
                    HasilTebasan.TerlaluPendek => "Tebasannya terlalu pendek. Tebas lebih panjang ya!",
                    HasilTebasan.TidakLewatPusat => "Tebasan harus lewat titik tengah, atau mulai dari titik tengah.",
                    HasilTebasan.Duplikat => "Garis itu sudah ada. Coba tebas di tempat lain.",
                    _ => _objek.SudahSamaBesar()
                        ? _objek.BuatUmpanBalik() + " Sekarang klik bagian yang diminta soal, lalu tekan Cek Jawaban."
                        : _objek.BuatUmpanBalik()
                };
            }
            _kanvas.Invalidate();
        }

        private void PilihBagian(Point klik)
        {
            if (_objek == null) return;
            if (!_objek.SudahSamaBesar())
            {
                _lblUmpanBalik.Text = "Potong dulu lingkarannya menjadi bagian yang sama besar.";
                return;
            }

            int indeks = _objek.CariIndeksBagian(new Titik(klik.X, klik.Y));
            if (indeks < 0) return;
            if (!_bagianTerpilih.Add(indeks)) _bagianTerpilih.Remove(indeks);
        }

        private void Kanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Mode soal cerita: tidak ada lingkaran, hanya petunjuk
            if (_objek == null)
            {
                using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Hitung jawabannya, tulis di kolom bawah, lalu tekan Cek Jawaban.",
                    Font, Brushes.DimGray, (RectangleF)_kanvas.ClientRectangle, format);
                return;
            }

            Titik pusat = _objek.Pusat;
            float r = (float)_objek.JariJari;
            var kotak = new RectangleF((float)pusat.X - r, (float)pusat.Y - r, 2 * r, 2 * r);

            // lingkaran (buah/pizza)
            using (var isi = new SolidBrush(Color.FromArgb(255, 183, 77)))
                g.FillEllipse(isi, kotak);

            // bagian terpilih (sudut mulai dan besar sudut dari logika, searah jarum jam seperti GDI+)
            IReadOnlyList<double> sudut = _objek.SudutPotongan;
            if (sudut.Count >= 2 && _bagianTerpilih.Count > 0)
            {
                IReadOnlyList<double> ukuran = _objek.UkuranBagian();
                using var pilih = new SolidBrush(Color.FromArgb(170, 76, 175, 80));
                foreach (int i in _bagianTerpilih)
                {
                    if (i < sudut.Count)
                        g.FillPie(pilih, kotak.X, kotak.Y, kotak.Width, kotak.Height, (float)sudut[i], (float)ukuran[i]);
                }
            }

            // garis potongan
            using (var garis = new Pen(Color.FromArgb(120, 60, 20), 3f))
            {
                foreach (double s in sudut)
                {
                    double rad = s * Math.PI / 180.0;
                    float ux = (float)(pusat.X + r * Math.Cos(rad));
                    float uy = (float)(pusat.Y + r * Math.Sin(rad));
                    g.DrawLine(garis, (float)pusat.X, (float)pusat.Y, ux, uy);
                }
                g.DrawEllipse(garis, kotak);
            }

            // jejak tebasan yang sedang digerakkan
            if (_tebasanAwal != null)
            {
                using var jejak = new Pen(Color.FromArgb(220, 211, 47, 47), 5f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                g.DrawLine(jejak, _tebasanAwal.Value, _tebasanSekarang);
            }

            // pecahan yang sedang dipilih
            if (_objek.SudahSamaBesar())
            {
                string teks = $"{_bagianTerpilih.Count}/{_objek.JumlahBagianTarget}";
                g.DrawString(teks, new Font(Font.FontFamily, 20f, FontStyle.Bold), Brushes.SaddleBrown, 16, 12);
            }
        }

        // =====================================================================
        //  SAMBUNGAN EVENT KE SesiPermainan (aktifkan setelah kontrak event dari Rayza jelas)
        //
        //  Di constructor (setelah InitializeControls):
        //      _sesi.OnObjekTerpotong += Sesi_OnObjekTerpotong;
        //      _sesi.OnLevelSelesai   += Sesi_OnLevelSelesai;
        //
        //  Handler (memanggil metode yang sudah ada di atas):
        //      private void Sesi_OnObjekTerpotong(object? s, ...) => TampilkanKartuRumus(...);
        //      private void Sesi_OnLevelSelesai(object? s, ...)   => PindahKeLayarHasil(skor);
        //
        //  Wajib berhenti berlangganan saat form ditutup agar tidak bocor memori:
        //      protected override void OnFormClosed(FormClosedEventArgs e)
        //      {
        //          _sesi.OnObjekTerpotong -= Sesi_OnObjekTerpotong;
        //          _sesi.OnLevelSelesai   -= Sesi_OnLevelSelesai;
        //          base.OnFormClosed(e);
        //      }
        // =====================================================================
    }
}