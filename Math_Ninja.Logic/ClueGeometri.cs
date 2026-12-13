namespace MathNinja.Logika;

public enum BentukIlustrasi { Persegi, PersegiPanjang, Segitiga }

public enum YangDitanya { Luas, Keliling, PanjangSisi }

/// <summary>
/// Membuat clue (petunjuk, bukan jawaban) untuk soal bangun datar Phase 2 dari teks soalnya.
/// Logika murni tanpa UI (K7).
/// </summary>
public static class ClueGeometri
{
    /// <summary>Mendeteksi bentuk dan apa yang ditanyakan, untuk menggambar ilustrasi Phase 2.</summary>
    public static (BentukIlustrasi Bentuk, YangDitanya Tanya) Analisis(string? teksSoal)
    {
        string t = (teksSoal ?? string.Empty).ToLowerInvariant();
        string akhir = KalimatTerakhir(t);

        BentukIlustrasi bentuk = t.Contains("triang") ? BentukIlustrasi.Segitiga
                               : t.Contains("rectang") ? BentukIlustrasi.PersegiPanjang
                               : BentukIlustrasi.Persegi;

        YangDitanya tanya = akhir.Contains("area") ? YangDitanya.Luas
                          : (akhir.Contains("perimeter") || akhir.Contains("fence")
                             || akhir.Contains("ribbon") || akhir.Contains("around")) ? YangDitanya.Keliling
                          : YangDitanya.PanjangSisi;

        return (bentuk, tanya);
    }

    public static string Buat(string? teksSoal)
    {
        string t = (teksSoal ?? string.Empty).ToLowerInvariant();
        string akhir = KalimatTerakhir(t);
        string awal = t.Substring(0, t.Length - akhir.Length);

        bool segitiga = t.Contains("triang");
        bool persegiPanjang = !segitiga && t.Contains("rectang");

        bool tanyaLuas = akhir.Contains("area");
        bool tanyaKeliling = akhir.Contains("perimeter") || akhir.Contains("fence")
                             || akhir.Contains("ribbon") || akhir.Contains("around");
        bool diketahuiLuas = awal.Contains("area");
        bool diketahuiKeliling = awal.Contains("perimeter") || awal.Contains("walks") || awal.Contains("around");
        bool ukuranBerubah = awal.Contains("longer") || awal.Contains("more") || awal.Contains("bigger");

        var baris = new List<string>();

        if (tanyaLuas) baris.Add(RumusLuas(segitiga, persegiPanjang));
        else if (tanyaKeliling) baris.Add(RumusKeliling(segitiga, persegiPanjang));
        else
        {
            if (diketahuiLuas) baris.Add(RumusLuas(segitiga, persegiPanjang));
            if (diketahuiKeliling) baris.Add(RumusKeliling(segitiga, persegiPanjang));
            if (baris.Count == 0)
            {
                baris.Add(RumusLuas(segitiga, persegiPanjang));
                baris.Add(RumusKeliling(segitiga, persegiPanjang));
            }
        }

        if (!tanyaLuas && !tanyaKeliling)
        {
            baris.Add(segitiga
                ? "Work backwards: base = (2 × area) ÷ height, and height = (2 × area) ÷ base."
                : persegiPanjang
                    ? "Work backwards: the missing side = area ÷ the other side."
                    : "Work backwards: side × side = area. Which number multiplied by itself gives the area?");
        }
        else if ((tanyaLuas && diketahuiKeliling) || (tanyaKeliling && diketahuiLuas))
        {
            baris.Add("This needs two steps. First use what the story tells you to find the missing length, then use the other formula.");
        }
        else if (ukuranBerubah)
        {
            baris.Add("The size changes! First work out the new length, then use the formula with the new number.");
        }
        else
        {
            baris.Add("Write down the numbers from the story, then put them into the formula.");
        }

        return string.Join("\n\n", baris);
    }

    private static string KalimatTerakhir(string t)
    {
        int i = t.LastIndexOf(". ", StringComparison.Ordinal);
        return i >= 0 ? t.Substring(i + 2) : t;
    }

    private static string RumusLuas(bool segitiga, bool persegiPanjang) =>
        segitiga ? "Area of a triangle = ½ × base × height."
        : persegiPanjang ? "Area of a rectangle = length × width."
        : "Area of a square = side × side.";

    private static string RumusKeliling(bool segitiga, bool persegiPanjang) =>
        segitiga ? "Perimeter of a triangle = add all three sides."
        : persegiPanjang ? "Perimeter of a rectangle = 2 × (length + width)."
        : "Perimeter of a square = 4 × side.";
}