namespace MathNinja.Logika;

public class SoalBangunDatar : Soal
{
    public string[] PilihanJawaban { get; }

    public SoalBangunDatar(
        int idSoal,
        string teks,
        string[] pilihanJawaban,
        string jawaban,
        string pembahasan,
        Level level
    ) : base(idSoal, teks, jawaban, pembahasan, level)
    {
        if (pilihanJawaban == null || pilihanJawaban.Length != 4)
            throw new ArgumentException("Soal harus memiliki 4 pilihan jawaban.");

        PilihanJawaban = pilihanJawaban;
    }

    public override bool CekJawaban(string jawabanPemain)
    {
        return string.Equals(
            jawabanPemain?.Trim(),
            Jawaban,
            StringComparison.OrdinalIgnoreCase
        );
    }
}
