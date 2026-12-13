using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace FormNavigation
{
    /// <summary>Palet warna, font, dan fungsi gambar bersama untuk semua layar (tema hutan buah).</summary>
    public static class Tema
    {
        public static readonly Color HijauGelap = Color.FromArgb(34, 92, 58);
        public static readonly Color Hijau = Color.FromArgb(72, 168, 84);
        public static readonly Color HijauMuda = Color.FromArgb(198, 230, 178);
        public static readonly Color Krem = Color.FromArgb(255, 250, 233);
        public static readonly Color Kuning = Color.FromArgb(255, 211, 77);
        public static readonly Color KuningGelap = Color.FromArgb(196, 140, 10);
        public static readonly Color Semangka = Color.FromArgb(230, 70, 84);
        public static readonly Color Teks = Color.FromArgb(38, 60, 46);
        public static readonly Color TeksLembut = Color.FromArgb(92, 116, 100);
        public static readonly Color Benar = Color.FromArgb(40, 140, 72);
        public static readonly Color Salah = Color.FromArgb(200, 60, 60);

        private static readonly Dictionary<string, Font> _fonts = new();
        private static readonly Dictionary<string, Image?> _gambar = new();

        /// <summary>Font Segoe UI yang di-cache (jangan di-Dispose).</summary>
        public static Font Huruf(float ukuran, FontStyle gaya = FontStyle.Regular)
        {
            string kunci = ukuran.ToString("0.##") + "|" + (int)gaya;
            if (!_fonts.TryGetValue(kunci, out Font? f))
            {
                f = new Font("Segoe UI", ukuran, gaya);
                _fonts[kunci] = f;
            }
            return f;
        }

        public static Color Ubah(Color c, int delta) =>
            Color.FromArgb(c.A,
                Math.Clamp(c.R + delta, 0, 255),
                Math.Clamp(c.G + delta, 0, 255),
                Math.Clamp(c.B + delta, 0, 255));

        /// <summary>Gambar dari Assets/Images (di-cache, jangan di-Dispose). Null bila tidak ada.</summary>
        public static Image? GambarBuah(string namaFile)
        {
            if (_gambar.TryGetValue(namaFile, out Image? ada)) return ada;

            Image? hasil = null;
            try
            {
                string lokasi = Path.Combine(AppContext.BaseDirectory, "Assets", "Images", namaFile);
                if (File.Exists(lokasi))
                {
                    using Image sumber = Image.FromFile(lokasi);
                    hasil = new Bitmap(sumber);
                }
            }
            catch
            {
                hasil = null;
            }
            _gambar[namaFile] = hasil;
            return hasil;
        }

        /// <summary>Menggambar buah hias (dengan bayangan) di dalam kotak sisi x sisi; tidak menggambar apa pun bila gambar tidak ada.</summary>
        public static void GambarBuahHias(Graphics g, string namaFile, float x, float y, float sisi = 96f)
        {
            Image? gambar = GambarBuah(namaFile);
            if (gambar == null) return;

            float skala = Math.Min(sisi / gambar.Width, sisi / gambar.Height);
            float lebar = gambar.Width * skala;
            float tinggi = gambar.Height * skala;

            using (var sb = new SolidBrush(Color.FromArgb(36, 0, 0, 0)))
                g.FillEllipse(sb, x + (sisi - lebar) / 2f, y + sisi - 10, lebar, 14);
            g.DrawImage(gambar, x + (sisi - lebar) / 2f, y + (sisi - tinggi), lebar, tinggi);
        }

        public static GraphicsPath KotakBulat(RectangleF r, float radius)
        {
            float maks = Math.Min(r.Width, r.Height) / 2f;
            if (radius > maks) radius = maks;
            float d = Math.Max(radius * 2f, 0.01f);
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Latar hutan: gradasi hijau muda + lingkaran lembut (bokeh) seperti referensi.</summary>
        public static void GambarLatar(Graphics g, Rectangle r)
        {
            if (r.Width <= 0 || r.Height <= 0) return;

            using (var b = new LinearGradientBrush(r, Color.FromArgb(210, 238, 204), Color.FromArgb(248, 252, 226), 90f))
                g.FillRectangle(b, r);

            SmoothingMode lama = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < 14; i++)
            {
                float fx = ((i * 37) % 100) / 100f;
                float fy = ((i * 61 + 13) % 100) / 100f;
                float rad = 22 + (i * 17) % 46;
                Color warna = (i % 3 == 0) ? Color.FromArgb(46, 255, 255, 255)
                            : (i % 3 == 1) ? Color.FromArgb(38, 120, 190, 110)
                                           : Color.FromArgb(34, 255, 224, 130);
                using var sb = new SolidBrush(warna);
                g.FillEllipse(sb, r.X + fx * r.Width - rad, r.Y + fy * r.Height - rad, rad * 2, rad * 2);
            }
            g.SmoothingMode = lama;
        }
    }

    /// <summary>Panel dengan double buffering agar gambar dan animasi tidak berkedip.</summary>
    public class PanelGambar : Panel
    {
        public PanelGambar()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    /// <summary>Kartu bulat dengan bayangan lembut (pengganti Panel biasa).</summary>
    public class PanelBulat : Panel
    {
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaIsi { get; set; } = Color.White;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaGaris { get; set; } = Tema.HijauMuda;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 18;

        public PanelBulat()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 12 || Height < 12) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var kartu = new RectangleF(1, 1, Width - 6, Height - 8);
            using (var bayang = Tema.KotakBulat(new RectangleF(kartu.X, kartu.Y + 4, kartu.Width, kartu.Height), Radius))
            using (var sb = new SolidBrush(Color.FromArgb(34, 0, 0, 0)))
                g.FillPath(sb, bayang);

            using (var jalur = Tema.KotakBulat(kartu, Radius))
            using (var isi = new SolidBrush(WarnaIsi))
            using (var garis = new Pen(WarnaGaris, 2f))
            {
                g.FillPath(isi, jalur);
                g.DrawPath(garis, jalur);
            }
        }
    }

    /// <summary>Tombol bulat bergradasi dengan efek hover dan tekan.</summary>
    public class TombolBulat : Button
    {
        private bool _hover;
        private bool _tekan;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaDasar { get; set; } = Tema.Hijau;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaTeks { get; set; } = Color.White;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 14;

        public TombolBulat()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw
                     | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Tema.Huruf(14f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _tekan = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _tekan = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _tekan = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs pe)
        {
            if (Width < 10 || Height < 10) return;

            Graphics g = pe.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color dasar = Enabled ? WarnaDasar : Color.FromArgb(196, 204, 196);
            if (Enabled && _hover) dasar = Tema.Ubah(dasar, 16);
            if (Enabled && _tekan) dasar = Tema.Ubah(dasar, -18);

            var sisiBawah = new RectangleF(1, 4, Width - 3, Height - 5);
            var atas = _tekan ? new RectangleF(1, 3, Width - 3, Height - 5)
                              : new RectangleF(1, 1, Width - 3, Height - 5);

            using (var jalurBawah = Tema.KotakBulat(sisiBawah, Radius))
            using (var sbBawah = new SolidBrush(Tema.Ubah(dasar, -45)))
                g.FillPath(sbBawah, jalurBawah);

            using (var jalur = Tema.KotakBulat(atas, Radius))
            using (var sikat = new LinearGradientBrush(atas, Tema.Ubah(dasar, 28), dasar, 90f))
                g.FillPath(sikat, jalur);

            using var fmt = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };
            using var sbTeks = new SolidBrush(Enabled ? WarnaTeks : Color.FromArgb(140, 150, 142));
            g.DrawString(Text, Font, sbTeks, atas, fmt);
        }
    }
}