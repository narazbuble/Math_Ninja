namespace MathNinja.Logika;

/// <summary>
/// Kelas dasar semua soal (abstract class, K3/K4). Tidak bisa dibuat langsung dengan new;
/// hanya lewat SoalPecahan dan SoalCerita. Atribut mengikuti diagram kelas proposal:
/// id_soal, teks, level, jawaban, cek_jawaban().
/// </summary>
public abstract class Soal
{
    // K1 Enkapsulasi: semua field private, diakses lewat properti read-only
    private readonly int _idSoal;
    private readonly string _teks;
    private readonly string _jawaban;
    private readonly string _pembahasan;
    private readonly Level _level;

    public int IdSoal => _idSoal;
    public string Teks => _teks;
    public string Jawaban => _jawaban;
    public string Pembahasan => _pembahasan;
    public Level Level => _level;

    // Constructor utama (paling lengkap)
    protected Soal(int idSoal, string teks, string jawaban, string pembahasan, Level level)
    {
        if (string.IsNullOrWhiteSpace(teks))
            throw new ArgumentException("Teks soal tidak boleh kosong.", nameof(teks));
        if (string.IsNullOrWhiteSpace(jawaban))
            throw new ArgumentException("Jawaban tidak boleh kosong.", nameof(jawaban));

        _idSoal = idSoal;
        _teks = teks.Trim();
        _jawaban = jawaban.Trim();
        _pembahasan = string.IsNullOrWhiteSpace(pembahasan)
            ? $"Jawaban yang benar adalah {jawaban.Trim()}."
            : pembahasan.Trim();
        _level = level;
    }

    // K5 Constructor chaining: versi tanpa pembahasan memanggil constructor utama lewat ": this(...)"
    protected Soal(int idSoal, string teks, string jawaban, Level level)
        : this(idSoal, teks, jawaban, string.Empty, level)
    {
    }

    // K3 Polimorfisme: cara memeriksa jawaban berbeda untuk tiap jenis soal
    public abstract bool CekJawaban(string jawabanPemain);

    // Umpan balik edukatif (Learning Feedback, D2 langkah 4): bukan hanya benar/salah.
    public virtual string BuatUmpanBalik(string jawabanPemain)
    {
        return CekJawaban(jawabanPemain)
            ? "Hebat, jawabanmu benar!"
            : $"Hampir tepat! Yuk pelajari langkahnya.\nJawaban benar: {Jawaban}\n{Pembahasan}";
    }
}