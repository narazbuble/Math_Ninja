using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FormNavigation
{
    /// <summary>"How to Play": petunjuk cara bermain (bukan clue soal; clue soal didapat setelah Phase 1).</summary>
    public class PetunjukForm : Form
    {
        private static readonly (string Judul, string Isi, Color Warna)[] Langkah =
        {
            ("Start", "Type a nickname (please don't use your real name), choose a level and press Start Game.", Tema.Hijau),
            ("Levels", "Easy has direct questions, Medium has short stories and Hard has long stories. " +
                       "Every level has 10 questions: fractions first (Phase 1), then shapes (Phase 2).", Tema.Hijau),
            ("Phase 1 · Fraction Challenge",
                       "Read the question. Swipe your mouse in a straight line through the centre of the fruit, " +
                       "or start at the centre and swipe to the edge. Cut the fruit into the number of equal parts the question asks for. " +
                       "Then click the part(s) to select them. They turn green. Press Check Answer when you are ready. " +
                       "Made a mistake? Press Reset Cuts.", Tema.Semangka),
            ("Earn a Clue", "Answer at least half of the Phase 1 questions correctly. A yellow Clue button pops out of the fruit " +
                            "and flies to the bottom-right corner of the screen.", Tema.KuningGelap),
            ("Phase 2 · Geometry Challenge",
                       "Read the question and look at the picture. Choose A, B, C or D and press Check Answer. " +
                       "Stuck? Tap the Clue button for a hint. It shows the formula and a tip, never the answer, " +
                       "and it never costs points.", Tema.Semangka),
            ("After each answer", "A card explains the answer step by step. Read it, then press Next.", Tema.Hijau),
            ("Score", "Every correct answer gives 10 points. Your score, level and time are saved on the High Scores board.", Tema.Hijau)
        };

        public PetunjukForm()
        {
            Text = "How to Play";
            ClientSize = new Size(760, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            DoubleBuffered = true;
            Font = Tema.Huruf(12f);
            BackColor = Tema.Krem;

            var gulir = new Panel
            {
                Location = new Point(20, 96),
                Size = new Size(720, 462),
                AutoScroll = true,
                BackColor = Color.FromArgb(226, 242, 210)
            };

            int lebarKartu = 690;   // menyisakan ruang untuk scrollbar
            int y = 4;
            for (int i = 0; i < Langkah.Length; i++)
            {
                var (judul, isi, warna) = Langkah[i];
                int lebarTeks = lebarKartu - 90;
                int tinggiTeks = TextRenderer.MeasureText(isi, Tema.Huruf(12f), new Size(lebarTeks, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 6;
                int tinggiKartu = Math.Max(84, 52 + tinggiTeks + 18);

                var kartu = new PanelBulat
                {
                    Location = new Point(0, y),
                    Size = new Size(lebarKartu, tinggiKartu),
                    WarnaGaris = warna,
                    Radius = 20
                };

                var angka = new Label
                {
                    Text = (i + 1).ToString(),
                    Font = Tema.Huruf(16f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = warna,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(16, 16),
                    Size = new Size(40, 40)
                };
                // lingkaran penuh untuk label angka
                var bulat = new GraphicsPath();
                bulat.AddEllipse(0, 0, 40, 40);
                angka.Region = new Region(bulat);

                var lblJudul = new Label
                {
                    Text = judul,
                    Font = Tema.Huruf(14f, FontStyle.Bold),
                    ForeColor = Tema.Teks,
                    BackColor = Color.White,
                    AutoSize = false,
                    Location = new Point(72, 14),
                    Size = new Size(lebarTeks, 30),
                    UseMnemonic = false
                };
                var lblIsi = new Label
                {
                    Text = isi,
                    Font = Tema.Huruf(12f),
                    ForeColor = Tema.TeksLembut,
                    BackColor = Color.White,
                    AutoSize = false,
                    Location = new Point(72, 48),
                    Size = new Size(lebarTeks, tinggiTeks),
                    UseMnemonic = false
                };

                kartu.Controls.Add(angka);
                kartu.Controls.Add(lblJudul);
                kartu.Controls.Add(lblIsi);
                gulir.Controls.Add(kartu);
                y += tinggiKartu + 10;
            }

            Controls.Add(gulir);

            var tutup = new TombolBulat
            {
                Text = "Got it!",
                WarnaDasar = Tema.Hijau,
                Size = new Size(200, 48),
                Location = new Point(280, 574)
            };
            tutup.Click += (s, e) => Close();
            Controls.Add(tutup);
            AcceptButton = tutup;
            CancelButton = tutup;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Tema.GambarLatar(g, ClientRectangle);

            Tema.GambarBuahHias(g, "apple.png", 36, 8, 80);
            Tema.GambarBuahHias(g, "peach.png", 640, 10, 80);

            using var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var sb = new SolidBrush(Tema.HijauGelap))
                g.DrawString("How to Play", Tema.Huruf(30f, FontStyle.Bold), sb, new RectangleF(0, 10, ClientSize.Width, 52), fmt);
            using (var sb = new SolidBrush(Tema.TeksLembut))
                g.DrawString("Scroll down to read all the steps.", Tema.Huruf(12f), sb, new RectangleF(0, 60, ClientSize.Width, 26), fmt);

            base.OnPaint(e);
        }
    }
}