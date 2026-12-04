namespace MathNinja.Logika;

/// <summary>Soal pecahan sederhana (Phase 1 - Fraction Challenge). Jawaban berbentuk "pembilang/penyebut".</summary>
public class SoalPecahan : Soal
{
    private readonly int _pembilang;
    private readonly int _penyebut;

    public int Pembilang => _pembilang;
    public int Penyebut => _penyebut;

    // base(...) mengirim data ke constructor Soal (pewarisan)
    public SoalPecahan(int idSoal, string teks, int pembilang, int penyebut, string pembahasan, Level level)
        : base(idSoal, teks, $"{pembilang}/{penyebut}", pembahasan, level)
    {
        if (penyebut <= 0)
            throw new ArgumentOutOfRangeException(nameof(penyebut), "Penyebut harus lebih dari 0.");
        if (pembilang < 0)
            throw new ArgumentOutOfRangeException(nameof(pembilang), "Pembilang tidak boleh negatif.");
        _pembilang = pembilang;
        _penyebut = penyebut;
    }

    // K3: override. 2/4 dianggap sama dengan 1/2 (perkalian silang).
    public override bool CekJawaban(string jawabanPemain)
    {
        if (!TryParsePecahan(jawabanPemain, out int p, out int q)) return false;
        return (long)p * _penyebut == (long)_pembilang * q;
    }

    private static bool TryParsePecahan(string? teks, out int pembilang, out int penyebut)
    {
        pembilang = 0; penyebut = 0;
        if (string.IsNullOrWhiteSpace(teks)) return false;
        var bagian = teks.Split('/');
        if (bagian.Length != 2) return false;
        return int.TryParse(bagian[0].Trim(), out pembilang)
            && int.TryParse(bagian[1].Trim(), out penyebut)
            && penyebut > 0;
    }

    public override string BuatUmpanBalik(string jawabanPemain)
    {
        if (CekJawaban(jawabanPemain)) return "Hebat, potonganmu sudah sama besar!";
        return $"Belum tepat. Bagi lingkaran menjadi {_penyebut} bagian sama besar, lalu ambil {_pembilang} bagian.\n{Pembahasan}";
    }
}