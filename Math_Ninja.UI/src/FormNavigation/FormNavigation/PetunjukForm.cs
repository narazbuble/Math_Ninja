using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormNavigation
{
    public class PetunjukForm : Form
    {
        public PetunjukForm()
        {
            InitializeForm();
            InitializeTabMateri();
        }

        private TabControl tabMateri = null!;

        private void InitializeForm()
        {
            Text = "Petunjuk Math Ninja";
            Size = new Size(700, 500);
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeTabMateri()
        {
            tabMateri = new TabControl
            {
                Location = new Point(20, 20),
                Size = new Size(640, 400)
            };

            Controls.Add(tabMateri);
            TambahkanTab("Persegi");
            TambahkanTab("Persegi Panjang");
            TambahkanTab("Segitiga");
            IsiMateriPersegi();
            IsiMateriPersegiPanjang();
            IsiMateriSegitiga();
        }

        private void TambahkanTab(string judul)
        {
            TabPage halaman = new TabPage(judul);
            tabMateri.TabPages.Add(halaman);
        }

        private void IsiMateriPersegi()
        {
            TabPage halaman = tabMateri.TabPages[0];

            Label materi = new Label
            {
                Text = "PERSEGI\n\n" +
                    "Persegi adalah bangun datar yang memiliki 4 sisi sama panjang " +
                    "dan 4 sudut siku-siku.\n\n" +
                    "Rumus Luas:\n" +
                    "L = sisi x sisi\n\n" +
                    "Rumus Keliling:\n" +
                    "K = 4 x sisi\n\n" +
                    "Contoh:\n" +
                    "Jika panjang sisi 5 cm:\n" +
                    "Luas = 5 x 5 = 25 cm²\n" +
                    "Keliling = 4 x 5 = 20 cm",
                Location = new Point(20, 20),
                Size = new Size(580, 330),
                Font = new Font("Arial", 14),
                AutoSize = false
            };

            halaman.Controls.Add(materi);
        }

        private void IsiMateriPersegiPanjang()
        {
            TabPage halaman = tabMateri.TabPages[1];

            Label materi = new Label
            {
                Text = "PERSEGI PANJANG\n\n" +
                    "Persegi panjang adalah bangun datar yang memiliki " +
                    "2 pasang sisi berhadapan sama panjang dan 4 sudut siku-siku.\n\n" +
                    "Rumus Luas:\n" +
                    "L = panjang x lebar\n\n" +
                    "Rumus Keliling:\n" +
                    "K = 2 x (panjang + lebar)\n\n" +
                    "Contoh:\n" +
                    "Panjang = 8 cm dan lebar = 4 cm\n" +
                    "Luas = 8 x 4 = 32 cm²\n" +
                    "Keliling = 2 x (8 + 4) = 24 cm",
                Location = new Point(20, 20),
                Size = new Size(580, 330),
                Font = new Font("Arial", 14),
                AutoSize = false
            };

            halaman.Controls.Add(materi);
        }

        private void IsiMateriSegitiga()
        {
            TabPage halaman = tabMateri.TabPages[2];

            Label materi = new Label
            {
                Text = "SEGITIGA\n\n" +
                    "Segitiga adalah bangun datar yang memiliki 3 sisi " +
                    "dan 3 sudut.\n\n" +
                    "Rumus Luas:\n" +
                    "L = 1/2 x alas x tinggi\n\n" +
                    "Rumus Keliling:\n" +
                    "K = sisi 1 + sisi 2 + sisi 3\n\n" +
                    "Contoh:\n" +
                    "Alas = 6 cm dan tinggi = 4 cm\n" +
                    "Luas = 1/2 x 6 x 4 = 12 cm²\n\n" +
                    "Jika panjang sisinya 3 cm, 4 cm, dan 5 cm:\n" +
                    "Keliling = 3 + 4 + 5 = 12 cm",
                Location = new Point(20, 20),
                Size = new Size(580, 330),
                Font = new Font("Arial", 14),
                AutoSize = false
            };

            halaman.Controls.Add(materi);
        }
    }
}