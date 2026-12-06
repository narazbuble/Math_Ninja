namespace MathNinja.Logika;

/// <summary>Satu kartu materi: judul pendek dan penjelasan ramah anak (kelas 3-4 SD).</summary>
public record KartuMateri(string Judul, string Isi);

/// <summary>
/// Materi pecahan sederhana yang ditampilkan sebelum/selama Phase 1.
/// Sumber rujukan: buku teks Kemendikbudristek dan kurikulum Cambridge Mathematics (sesuai proposal);
/// isinya perlu dikonfirmasi guru (validasi isi, bagian G proposal).
/// </summary>
public static class MateriPecahan
{
    private static readonly IReadOnlyList<KartuMateri> _kartu = new List<KartuMateri>
    {
        new("Apa itu pecahan?",
            "Pecahan adalah bagian dari satu benda utuh yang dibagi sama besar. " +
            "Contoh: satu pizza dipotong menjadi 4 bagian sama besar. Satu potong adalah satu bagian dari pizza itu."),

        new("Penyebut: banyak bagian seluruhnya",
            "Angka di bawah garis pecahan disebut penyebut. Penyebut menunjukkan benda dibagi menjadi berapa bagian sama besar. " +
            "Pada 3/4, penyebutnya 4, artinya benda dibagi menjadi 4 bagian."),

        new("Pembilang: bagian yang diambil",
            "Angka di atas garis pecahan disebut pembilang. Pembilang menunjukkan berapa bagian yang diambil atau dimakan. " +
            "Pada 3/4, pembilangnya 3, artinya kita mengambil 3 dari 4 bagian."),

        new("Bagiannya harus sama besar",
            "Pecahan hanya benar kalau semua bagiannya sama besar. " +
            "Kalau satu potongan lebih besar dari yang lain, benda itu belum terbagi menjadi pecahan yang sama."),

        new("Cara membaca pecahan",
            "1/2 dibaca setengah. 1/3 dibaca sepertiga. 1/4 dibaca seperempat. 3/4 dibaca tiga perempat. " +
            "Pecahan lain dibaca pembilang dulu, lalu penyebut, misalnya 5/8 dibaca lima per delapan."),

        new("Pecahan yang sama besar",
            "Potongan yang banyak bisa jadi sama besar dengan potongan yang sedikit. " +
            "Contoh: 2/4 pizza sama banyaknya dengan 1/2 pizza, dan 3/6 sama dengan 1/2. " +
            "Kalau pizza dibagi lebih banyak, potongannya lebih kecil, tetapi kita mengambil lebih banyak potongan."),

        new("Cara bermain Math Ninja",
            "Tebas lingkaran menjadi bagian-bagian sama besar sesuai soal. " +
            "Tebas lurus lewat titik tengah, atau mulai dari titik tengah menuju tepi. " +
            "Setelah itu, tunjukkan pecahan yang diminta soal."),
    };

    public static IReadOnlyList<KartuMateri> Kartu => _kartu;
}