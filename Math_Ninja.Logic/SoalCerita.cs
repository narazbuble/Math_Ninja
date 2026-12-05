using System.Globalization;

namespace MathNinja.Logika;

public enum JenisHitung { Luas, Keliling }

/// <summary>
/// Soal cerita luas/keliling (Phase 2 - Geometry Challenge). Jawaban dihitung dari objek
/// IBangunDatar (Rizqy), jadi SoalCerita "memakai" IBangunDatar (komposisi), bukan mewarisinya.
/// </summary>
public class SoalCerita : Soal
{
    private readonly IBangunDatar _bangun;
    private readonly JenisHitung _jenis;

    public JenisHitung Jenis => _jenis;

    public SoalCerita(int idSoal, string teks, IBangunDatar bangun, JenisHitung jenis, Level level)
        : base(idSoal, teks, Hitung(bangun, jenis).ToString(CultureInfo.InvariantCulture), BuatPembahasan(bangun, jenis), level)
    {
        _bangun = bangun;
        _jenis = jenis;
    }

    private static double Hitung(IBangunDatar bangun, JenisHitung jenis)
    {
        ArgumentNullException.ThrowIfNull(bangun);
        return jenis == JenisHitung.Luas ? bangun.HitungLuas() : bangun.HitungKeliling();
    }

    private static string BuatPembahasan(IBangunDatar bangun, JenisHitung jenis)
    {
        string nama = jenis == JenisHitung.Luas ? "Luas" : "Keliling";
        string hasil = Hitung(bangun, jenis).ToString(CultureInfo.InvariantCulture);
        return $"Langkah 1: ingat rumusnya -> {bangun.TampilkanRumus()}\nLangkah 2: masukkan angka dari soal.\n{nama} = {hasil}";
    }

    // K3: override. Terima "24", "24,5", atau "24.5".
    public override bool CekJawaban(string jawabanPemain)
    {
        if (string.IsNullOrWhiteSpace(jawabanPemain)) return false;
        string teks = jawabanPemain.Trim().Replace(',', '.');
        if (!double.TryParse(teks, NumberStyles.Float, CultureInfo.InvariantCulture, out double angka))
            return false;
        return Math.Abs(angka - Hitung(_bangun, _jenis)) < 0.001;
    }
}