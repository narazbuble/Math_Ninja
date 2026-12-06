using System.Linq;

namespace MathNinja.Logika;

/// <summary>
/// 10 soal pecahan untuk Phase 1 (Fraction Challenge): 4 Easy, 3 Medium, 3 Hard.
/// Id 1-10 (bangun datar: 11-20, soal cerita Hard: 21-30) supaya tidak bentrok antar anggota.
/// Jumlah bagian yang harus dipotong pemain = Penyebut soal (dipakai SesiPermainan untuk ObjekPotong).
/// Jawaban diperiksa dengan perkalian silang, jadi 2/6 dan 1/3 sama-sama dianggap benar.
/// </summary>
public static class DataSoalPecahan
{
    private static readonly IReadOnlyList<SoalPecahan> _semua = new List<SoalPecahan>
    {
        // ---------- EASY ----------
        new SoalPecahan(1,
            "Potong lingkaran menjadi 2 bagian sama besar. Tunjukkan 1 bagian!",
            1, 2,
            "Lingkaran dibagi 2 sama besar, jadi penyebutnya 2. Kamu mengambil 1 bagian, jadi pembilangnya 1. Pecahannya 1/2 (setengah).",
            Level.Easy),

        new SoalPecahan(2,
            "Potong lingkaran menjadi 4 bagian sama besar. Tunjukkan 1 bagian!",
            1, 4,
            "Lingkaran dibagi 4 sama besar, jadi penyebutnya 4. Kamu mengambil 1 bagian, jadi pembilangnya 1. Pecahannya 1/4 (seperempat).",
            Level.Easy),

        new SoalPecahan(3,
            "Potong lingkaran menjadi 3 bagian sama besar. Tunjukkan 1 bagian!",
            1, 3,
            "Lingkaran dibagi 3 sama besar, jadi penyebutnya 3. Kamu mengambil 1 bagian, jadi pembilangnya 1. Pecahannya 1/3 (sepertiga).",
            Level.Easy),

        new SoalPecahan(4,
            "Eka punya pizza bulat. Potong pizza menjadi 4 bagian sama besar. Eka makan 3 bagian. Berapa pecahan pizza yang dimakan Eka?",
            3, 4,
            "Pizza dibagi 4 sama besar, jadi penyebutnya 4. Eka makan 3 bagian, jadi pembilangnya 3. Pecahan yang dimakan Eka adalah 3/4 (tiga perempat).",
            Level.Easy),

        // ---------- MEDIUM ----------
        new SoalPecahan(5,
            "Roti bulat dipotong menjadi 8 bagian sama besar. Eka makan 3 bagian. Berapa pecahan roti yang masih tersisa?",
            5, 8,
            "Roti dibagi 8 sama besar, jadi penyebutnya 8. Roti yang sudah dimakan 3 bagian, sisanya 8 - 3 = 5 bagian. Pecahan roti yang tersisa adalah 5/8.",
            Level.Medium),

        new SoalPecahan(6,
            "Potong coklat bulat menjadi 6 bagian sama besar. Tunjukkan 2 bagian!",
            2, 6,
            "Coklat dibagi 6 sama besar, jadi penyebutnya 6. Kamu mengambil 2 bagian, jadi pembilangnya 2. Pecahannya 2/6. Tahukah kamu? 2/6 sama besar dengan 1/3, jadi 1/3 juga benar.",
            Level.Medium),

        new SoalPecahan(7,
            "Potong lingkaran menjadi 5 bagian sama besar. Tunjukkan 2 bagian!",
            2, 5,
            "Lingkaran dibagi 5 sama besar, jadi penyebutnya 5. Kamu mengambil 2 bagian, jadi pembilangnya 2. Pecahannya 2/5. Tips: untuk jumlah bagian ganjil, tebas dari titik tengah ke tepi.",
            Level.Medium),

        // ---------- HARD ----------
        new SoalPecahan(8,
            "Kue bulat dipotong menjadi 8 bagian sama besar. Eka makan 2 bagian dan Budi makan 3 bagian. Berapa pecahan kue yang masih tersisa?",
            3, 8,
            "Kue dibagi 8 sama besar, jadi penyebutnya 8. Yang dimakan 2 + 3 = 5 bagian. Sisanya 8 - 5 = 3 bagian. Pecahan kue yang tersisa adalah 3/8.",
            Level.Hard),

        new SoalPecahan(9,
            "Pizza dipotong menjadi 6 bagian sama besar. Adik makan 1 bagian dan Eka makan 2 bagian. Berapa pecahan pizza yang sudah dimakan?",
            3, 6,
            "Pizza dibagi 6 sama besar, jadi penyebutnya 6. Yang dimakan 1 + 2 = 3 bagian. Pecahannya 3/6. Tahukah kamu? 3/6 sama besar dengan 1/2 (setengah), jadi 1/2 juga benar.",
            Level.Hard),

        new SoalPecahan(10,
            "Potong lingkaran menjadi 7 bagian sama besar. Tunjukkan 4 bagian!",
            4, 7,
            "Lingkaran dibagi 7 sama besar, jadi penyebutnya 7. Kamu mengambil 4 bagian, jadi pembilangnya 4. Pecahannya 4/7. Tips: tebas dari titik tengah ke tepi, setiap bagian besarnya sama.",
            Level.Hard),
    };

    public static IReadOnlyList<SoalPecahan> Semua => _semua;

    public static IReadOnlyList<SoalPecahan> AmbilPerLevel(Level level) =>
        _semua.Where(s => s.Level == level).ToList();
}