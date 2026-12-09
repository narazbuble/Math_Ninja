using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using MathNinja.Logika;

namespace FormNavigation
{
    public class HighScoreForm : Form
    {
        public HighScoreForm()
        {
            InitializeForm();
            MuatHighScore();
        }

        private void InitializeForm()
        {
            this.Text = "High Scores";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(600, 400);
            daftarSkorListBox = new ListBox
            {
                Location = new Point(30, 80),
                Size = new Size(520, 250),
                Font = new Font("Arial", 12)
            };
            this.Controls.Add(daftarSkorListBox);

            Label label = new Label
            {
                Text = "High Scores",
                Font = new Font("Arial", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(110, 20)
            };
            this.Controls.Add(label);
        }

        private ListBox daftarSkorListBox;
        private string lokasiFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "AppData",
            "LocalLow",
            "MathNinja",
            "data_skor.json"
        );

        private void MuatHighScore()
        {
            IPenyimpanan penyimpanan = new PenyimpananJson(lokasiFile);
            List<DataSkor> daftarSkor = penyimpanan.AmbilSemua();
            daftarSkorListBox.Items.Clear();
            var urutanSkor = daftarSkor
                .OrderByDescending(data => data.Skor)
                .ToList();
            foreach (DataSkor data in urutanSkor)
            {
                daftarSkorListBox.Items.Add(
                    $"{data.NamaPemain} | {data.Level} | Skor: {data.Skor} | Waktu: {data.WaktuPenyelesaian:F1} detik"
                );
            }
        }
    }
}