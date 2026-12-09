
using System.Collections.Generic;
using System.Linq;

namespace MathNinja.Logika;

public static class DataSoalBangunDatar
{
    private static readonly IReadOnlyList<SoalBangunDatar> _semua =
        new List<SoalBangunDatar>
        {
            // ---- MATERI PERSEGI ----

            // Level Easy
            new SoalBangunDatar(
                11,
                "Sebuah persegi memiliki panjang sisi 4 cm. Berapakah luas persegi tersebut?",
                new[] { "A. 8 cm²", "B. 12 cm²", "C. 16 cm²", "D. 20 cm²" },
                "C",
                "Luas persegi = sisi × sisi = 4 × 4 = 16 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                12,
                "Sebuah persegi memiliki panjang sisi 6 cm. Berapakah kelilingnya?",
                new[] { "A. 12 cm", "B. 18 cm", "C. 24 cm", "D. 36 cm" },
                "C",
                "Keliling persegi = 4 × sisi = 4 × 6 = 24 cm.",
                Level.Easy
            ),

            new SoalBangunDatar(
                13,
                "Jika sebuah persegi memiliki sisi 5 cm, berapakah luasnya?",
                new[] { "A. 10 cm²", "B. 20 cm²", "C. 25 cm²", "D. 30 cm²" },
                "C",
                "Luas persegi = 5 × 5 = 25 cm².",
                Level.Easy
            ),

            // Level Medium
            new SoalBangunDatar(
                14,
                "Sebuah taman berbentuk persegi memiliki sisi 9 meter. Berapakah keliling taman tersebut?",
                new[] { "A. 18 meter", "B. 27 meter", "C. 36 meter", "D. 81 meter" },
                "C",
                "Keliling = 4 × 9 = 36 meter.",
                Level.Medium
            ),

            new SoalBangunDatar(
                15,
                "Luas sebuah persegi adalah 64 cm². Berapakah panjang sisinya?",
                new[] { "A. 6 cm", "B. 7 cm", "C. 8 cm", "D. 9 cm" },
                "C",
                "Sisi = √64 = 8 cm, karena 8 × 8 = 64.",
                Level.Medium
            ),

            new SoalBangunDatar(
                16,
                "Sebuah persegi memiliki keliling 40 cm. Berapakah luasnya?",
                new[] { "A. 64 cm²", "B. 81 cm²", "C. 100 cm²", "D. 120 cm²" },
                "C",
                "Sisi = 40 ÷ 4 = 10 cm. Luas = 10 × 10 = 100 cm².",
                Level.Medium
            ),

            // Level Hard
            new SoalBangunDatar(
                17,
                "Sebuah lapangan berbentuk persegi memiliki luas 144 m². Berapakah keliling lapangan tersebut?",
                new[] { "A. 36 m", "B. 42 m", "C. 48 m", "D. 56 m" },
                "C",
                "Sisi = √144 = 12 m. Keliling = 4 × 12 = 48 m.",
                Level.Hard
            ),

            new SoalBangunDatar(
                18,
                "Sebuah persegi memiliki sisi 12 cm. Jika panjang sisinya bertambah 3 cm, berapakah luas persegi yang baru?",
                new[] { "A. 144 cm²", "B. 169 cm²", "C. 196 cm²", "D. 225 cm²" },
                "D",
                "Sisi baru = 12 + 3 = 15 cm. Luas = 15 × 15 = 225 cm².",
                Level.Hard
            ),

            new SoalBangunDatar(
                19,
                "Keliling sebuah persegi adalah 60 cm. Berapakah luas persegi tersebut?",
                new[] { "A. 196 cm²", "B. 210 cm²", "C. 225 cm²", "D. 256 cm²" },
                "C",
                "Sisi = 60 ÷ 4 = 15 cm. Luas = 15 × 15 = 225 cm².",
                Level.Hard
            ),

            // ---- MATERI PERSEGI PANJANG ----

            // Level Easy
            new SoalBangunDatar(
                20,
                "Sebuah persegi panjang memiliki panjang 8 cm dan lebar 4 cm. Berapakah luasnya?",
                new[] { "A. 12 cm²", "B. 24 cm²", "C. 32 cm²", "D. 40 cm²" },
                "C",
                "Luas = panjang × lebar = 8 × 4 = 32 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                21,
                "Panjang sebuah persegi panjang adalah 10 cm dan lebarnya 5 cm. Berapakah kelilingnya?",
                new[] { "A. 15 cm", "B. 25 cm", "C. 30 cm", "D. 50 cm" },
                "C",
                "Keliling = 2 × (10 + 5) = 30 cm.",
                Level.Easy
            ),

            new SoalBangunDatar(
                22,
                "Sebuah buku berbentuk persegi panjang memiliki panjang 15 cm dan lebar 10 cm. Berapakah luasnya?",
                new[] { "A. 100 cm²", "B. 125 cm²", "C. 150 cm²", "D. 200 cm²" },
                "C",
                "Luas = 15 × 10 = 150 cm².",
                Level.Easy
            ),

            // Level Medium
            new SoalBangunDatar(
                23,
                "Sebuah persegi panjang memiliki luas 72 cm² dan lebar 8 cm. Berapakah panjangnya?",
                new[] { "A. 7 cm", "B. 8 cm", "C. 9 cm", "D. 10 cm" },
                "C",
                "Panjang = luas ÷ lebar = 72 ÷ 8 = 9 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                24,
                "Sebuah halaman berbentuk persegi panjang memiliki panjang 15 meter dan lebar 7 meter. Berapakah kelilingnya?",
                new[] { "A. 22 m", "B. 34 m", "C. 44 m", "D. 105 m" },
                "C",
                "Keliling = 2 × (15 + 7) = 44 m.",
                Level.Medium
            ),

            new SoalBangunDatar(
                25,
                "Keliling sebuah persegi panjang adalah 50 cm. Jika panjangnya 15 cm, berapakah lebarnya?",
                new[] { "A. 5 cm", "B. 10 cm", "C. 15 cm", "D. 20 cm" },
                "B",
                "25 = 15 + lebar. Lebar = 25 - 15 = 10 cm.",
                Level.Medium
            ),

            // Level Hard
            new SoalBangunDatar(
                26,
                "Sebuah persegi panjang memiliki panjang 20 cm dan lebar 12 cm. Jika lebarnya bertambah 3 cm, berapakah luas yang baru?",
                new[] { "A. 240 cm²", "B. 260 cm²", "C. 300 cm²", "D. 320 cm²" },
                "C",
                "Lebar baru = 12 + 3 = 15 cm. Luas baru = 20 × 15 = 300 cm².",
                Level.Hard
            ),

            new SoalBangunDatar(
                27,
                "Luas sebuah persegi panjang adalah 120 cm². Jika panjangnya 15 cm, berapakah kelilingnya?",
                new[] { "A. 40 cm", "B. 42 cm", "C. 46 cm", "D. 50 cm" },
                "C",
                "Lebar = 120 ÷ 15 = 8 cm. Keliling = 2 × (15 + 8) = 46 cm.",
                Level.Hard
            ),

            new SoalBangunDatar(
                28,
                "Sebuah kebun berbentuk persegi panjang memiliki keliling 64 meter. Jika panjangnya 20 meter, berapakah luas kebun tersebut?",
                new[] { "A. 200 m²", "B. 220 m²", "C. 240 m²", "D. 260 m²" },
                "C",
                "Setengah keliling = 64 ÷ 2 = 32. Lebar = 32 - 20 = 12 m. Luas = 20 × 12 = 240 m².",
                Level.Hard
            ),

            // ---- MATERI SEGITIGA ----

            // Level Easy
            new SoalBangunDatar(
                29,
                "Sebuah segitiga memiliki alas 8 cm dan tinggi 6 cm. Berapakah luasnya?",
                new[] { "A. 14 cm²", "B. 24 cm²", "C. 48 cm²", "D. 56 cm²" },
                "B",
                "Luas = ½ × alas × tinggi = ½ × 8 × 6 = 24 cm².",
                Level.Easy
            ),

            new SoalBangunDatar(
                30,
                "Sebuah segitiga memiliki panjang sisi 5 cm, 5 cm, dan 6 cm. Berapakah kelilingnya?",
                new[] { "A. 10 cm", "B. 15 cm", "C. 16 cm", "D. 20 cm" },
                "C",
                "Keliling = 5 + 5 + 6 = 16 cm.",
                Level.Easy
            ),

            new SoalBangunDatar(
                31,
                "Sebuah segitiga memiliki alas 10 cm dan tinggi 4 cm. Berapakah luasnya?",
                new[] { "A. 14 cm²", "B. 20 cm²", "C. 40 cm²", "D. 80 cm²" },
                "B",
                "Luas = ½ × 10 × 4 = 20 cm².",
                Level.Easy
            ),

            // Level Medium
            new SoalBangunDatar(
                32,
                "Sebuah segitiga memiliki luas 30 cm² dan alas 10 cm. Berapakah tingginya?",
                new[] { "A. 3 cm", "B. 5 cm", "C. 6 cm", "D. 8 cm" },
                "C",
                "Tinggi = (2 × luas) ÷ alas = 60 ÷ 10 = 6 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                33,
                "Sebuah segitiga memiliki panjang sisi 8 cm, 10 cm, dan 12 cm. Berapakah kelilingnya?",
                new[] { "A. 20 cm", "B. 25 cm", "C. 30 cm", "D. 35 cm" },
                "C",
                "Keliling = 8 + 10 + 12 = 30 cm.",
                Level.Medium
            ),

            new SoalBangunDatar(
                34,
                "Sebuah segitiga memiliki alas 12 cm dan tinggi 9 cm. Berapakah luasnya?",
                new[] { "A. 48 cm²", "B. 54 cm²", "C. 72 cm²", "D. 108 cm²" },
                "B",
                "Luas = ½ × 12 × 9 = 54 cm².",
                Level.Medium
            ),

            // Level Hard
            new SoalBangunDatar(
                35,
                "Sebuah segitiga memiliki luas 84 cm² dan tinggi 12 cm. Berapakah panjang alasnya?",
                new[] { "A. 10 cm", "B. 12 cm", "C. 14 cm", "D. 16 cm" },
                "C",
                "Alas = (2 × luas) ÷ tinggi = 168 ÷ 12 = 14 cm.",
                Level.Hard
            ),

            new SoalBangunDatar(
                36,
                "Sebuah segitiga sama sisi memiliki panjang sisi 15 cm. Berapakah kelilingnya?",
                new[] { "A. 30 cm", "B. 35 cm", "C. 40 cm", "D. 45 cm" },
                "D",
                "Keliling segitiga sama sisi = 3 × sisi = 3 × 15 = 45 cm.",
                Level.Hard
            ),

            new SoalBangunDatar(
                37,
                "Sebuah segitiga memiliki alas 16 cm dan tinggi 10 cm. Jika alasnya bertambah 4 cm dan tingginya tetap, berapakah luas yang baru?",
                new[] { "A. 80 cm²", "B. 90 cm²", "C. 100 cm²", "D. 120 cm²" },
                "C",
                "Alas baru = 16 + 4 = 20 cm. Luas baru = ½ × 20 × 10 = 100 cm².",
                Level.Hard
            ),

            // ---- SOAL CAMPURAN ----

            new SoalBangunDatar(
                38,
                "Bangun datar yang memiliki empat sisi sama panjang dan empat sudut siku-siku disebut ...",
                new[] { "A. Segitiga", "B. Persegi", "C. Persegi panjang", "D. Trapesium" },
                "B",
                "Persegi memiliki empat sisi sama panjang dan empat sudut siku-siku.",
                Level.Easy
            ),

            new SoalBangunDatar(
                39,
                "Rumus untuk menghitung luas segitiga adalah ...",
                new[] { "A. Alas × tinggi", "B. 2 × (panjang + lebar)", "C. ½ × alas × tinggi", "D. 4 × sisi" },
                "C",
                "Rumus luas segitiga adalah setengah dikali alas dikali tinggi.",
                Level.Medium
            ),

            new SoalBangunDatar(
                40,
                "Sebuah persegi panjang dan sebuah persegi masing-masing memiliki luas 36 cm². Jika sisi persegi adalah 6 cm, berapakah keliling perseginya?",
                new[] { "A. 18 cm", "B. 24 cm", "C. 30 cm", "D. 36 cm" },
                "B",
                "Keliling persegi = 4 × sisi = 4 × 6 = 24 cm.",
                Level.Medium
            )
        };

    public static IReadOnlyList<SoalBangunDatar> Semua => _semua;

    public static IReadOnlyList<SoalBangunDatar> AmbilPerLevel(Level level)
    {
        return _semua.Where(soal => soal.Level == level).ToList();
    }
}
