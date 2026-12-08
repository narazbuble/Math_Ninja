using System.Linq;

namespace MathNinja.Logika;

/// <summary>Titik 2D murni (tanpa System.Drawing) supaya proyek Logika bebas dari WinForms (K7).</summary>
public readonly record struct Titik(double X, double Y);

/// <summary>Hasil satu tebasan, dipakai untuk umpan balik edukatif.</summary>
public enum HasilTebasan { Diterima, TerlaluPendek, TidakLewatPusat, Duplikat }

/// <summary>
/// Logika slicing Phase 1 (Fraction Challenge): lingkaran harus dibagi menjadi N bagian sama besar.
/// Aturan tebasan:
///  1. Tebasan melewati pusat dari sisi ke sisi  -> dua potongan jari-jari (sudut s dan s+180).
///  2. Tebasan dimulai (atau berakhir) dari pusat -> satu potongan jari-jari (untuk 3, 5, 7 bagian).
/// Bagian sama besar jika jumlah potongan = N dan setiap sudut antar-potongan mendekati 360/N.
/// Kelas ini tidak tahu apa pun tentang UI: UI hanya mengirim titik awal dan akhir tebasan.
/// </summary>
public class ObjekPotong
{
    private const double SudutDuplikat = 3.0;        // derajat: tebasan hampir sama dianggap duplikat
    private const double RasioToleransiPusat = 0.25; // seberapa dekat ke pusat dianggap "lewat pusat"
    private const double RasioTebasanMinimal = 0.3;  // tebasan terlalu pendek diabaikan

    // K1 Enkapsulasi: semua data private, perubahan hanya lewat method
    private readonly Titik _pusat;
    private readonly double _jariJari;
    private readonly int _jumlahBagian;
    private readonly double _toleransiSudut;
    private readonly List<double> _sudutPotongan = new();

    public Titik Pusat => _pusat;
    public double JariJari => _jariJari;
    public int JumlahBagianTarget => _jumlahBagian;
    public IReadOnlyList<double> SudutPotongan => _sudutPotongan.AsReadOnly();

    /// <summary>Banyak bagian lingkaran saat ini (0 atau 1 potongan = masih satu lingkaran utuh).</summary>
    public int JumlahBagianSaatIni => _sudutPotongan.Count < 2 ? 1 : _sudutPotongan.Count;

    // Constructor utama
    public ObjekPotong(Titik pusat, double jariJari, int jumlahBagian, double toleransiSudut)
    {
        if (jariJari <= 0)
            throw new ArgumentOutOfRangeException(nameof(jariJari), "Jari-jari harus lebih dari 0.");
        if (jumlahBagian < 2)
            throw new ArgumentOutOfRangeException(nameof(jumlahBagian), "Jumlah bagian minimal 2.");
        if (toleransiSudut <= 0 || toleransiSudut >= 180.0 / jumlahBagian)
            throw new ArgumentOutOfRangeException(nameof(toleransiSudut), "Toleransi sudut tidak valid.");

        _pusat = pusat;
        _jariJari = jariJari;
        _jumlahBagian = jumlahBagian;
        _toleransiSudut = toleransiSudut;
    }

    // K5 Constructor chaining: toleransi bawaan 10 derajat, diperkecil bila bagiannya banyak
    public ObjekPotong(Titik pusat, double jariJari, int jumlahBagian)
        : this(pusat, jariJari, jumlahBagian, Math.Min(10.0, 90.0 / Math.Max(jumlahBagian, 1)))
    {
    }

    /// <summary>Memproses satu tebasan dari titik awal ke titik akhir.</summary>
    public HasilTebasan TambahTebasan(Titik awal, Titik akhir)
    {
        double ax = awal.X - _pusat.X, ay = awal.Y - _pusat.Y;
        double bx = akhir.X - _pusat.X, by = akhir.Y - _pusat.Y;
        double panjang = Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay));
        if (panjang < _jariJari * RasioTebasanMinimal) return HasilTebasan.TerlaluPendek;

        double toleransiPusat = _jariJari * RasioToleransiPusat;
        double jarakAwal = Math.Sqrt(ax * ax + ay * ay);
        double jarakAkhir = Math.Sqrt(bx * bx + by * by);
        var sudutBaru = new List<double>();

        if (jarakAwal <= toleransiPusat && jarakAkhir > toleransiPusat)
        {
            sudutBaru.Add(HitungSudut(bx, by));   // dari pusat keluar: satu potongan jari-jari
        }
        else if (jarakAkhir <= toleransiPusat && jarakAwal > toleransiPusat)
        {
            sudutBaru.Add(HitungSudut(ax, ay));   // dari luar menuju pusat: satu potongan jari-jari
        }
        else
        {
            double jarakGaris = Math.Abs(ax * by - ay * bx) / panjang; // jarak pusat ke garis tebasan
            bool beradaDiDuaSisi = ax * bx + ay * by < 0;               // awal dan akhir berseberangan
            if (jarakGaris > toleransiPusat || !beradaDiDuaSisi) return HasilTebasan.TidakLewatPusat;

            double arah = HitungSudut(bx - ax, by - ay);
            sudutBaru.Add(arah);                       // satu sisi garis
            sudutBaru.Add(Normalisasi(arah + 180));    // sisi seberangnya
        }

        bool adaYangBaru = false;
        foreach (double s in sudutBaru)
        {
            if (!SudahAda(s))
            {
                _sudutPotongan.Add(s);
                adaYangBaru = true;
            }
        }
        if (!adaYangBaru) return HasilTebasan.Duplikat;

        _sudutPotongan.Sort();
        return HasilTebasan.Diterima;
    }

    /// <summary>Besar tiap bagian (derajat), berurutan searah sudut potongan.</summary>
    public IReadOnlyList<double> UkuranBagian()
    {
        if (_sudutPotongan.Count < 2) return new[] { 360.0 };

        var hasil = new List<double>();
        for (int i = 0; i < _sudutPotongan.Count; i++)
        {
            int berikut = (i + 1) % _sudutPotongan.Count;
            double selisih = _sudutPotongan[berikut] - _sudutPotongan[i];
            if (selisih <= 0) selisih += 360;
            hasil.Add(selisih);
        }
        return hasil;
    }

    /// <summary>True bila jumlah bagian tepat N dan semua bagian hampir sama besar (360/N).</summary>
    public bool SudahSamaBesar()
    {
        if (_sudutPotongan.Count != _jumlahBagian) return false;
        double target = 360.0 / _jumlahBagian;
        return UkuranBagian().All(u => Math.Abs(u - target) <= _toleransiSudut);
    }

    /// <summary>
    /// Mencari bagian (indeks sesuai UkuranBagian) yang berisi titik klik. -1 bila di luar lingkaran
    /// atau lingkaran belum terpotong. Logika ada di sini (bukan di Form) supaya tetap murni (K7).
    /// </summary>
    public int CariIndeksBagian(Titik titik)
    {
        if (_sudutPotongan.Count < 2) return -1;

        double dx = titik.X - _pusat.X, dy = titik.Y - _pusat.Y;
        if (Math.Sqrt(dx * dx + dy * dy) > _jariJari) return -1;

        double sudut = HitungSudut(dx, dy);
        for (int i = 0; i < _sudutPotongan.Count; i++)
        {
            double mulai = _sudutPotongan[i];
            double akhir = _sudutPotongan[(i + 1) % _sudutPotongan.Count];
            if (akhir <= mulai) akhir += 360;
            double s = sudut < mulai ? sudut + 360 : sudut;
            if (s >= mulai && s < akhir) return i;
        }
        return -1;
    }

    /// <summary>Umpan balik edukatif untuk anak (bukan hanya benar/salah).</summary>
    public string BuatUmpanBalik()
    {
        if (_sudutPotongan.Count == 0)
            return $"Tebas lingkarannya! Bagi menjadi {_jumlahBagian} bagian sama besar. Mulai dari titik tengah ya.";

        if (SudahSamaBesar())
            return $"Hebat! Lingkaran terbagi menjadi {_jumlahBagian} bagian sama besar. Setiap bagian adalah 1/{_jumlahBagian}.";

        int sekarang = JumlahBagianSaatIni;
        if (sekarang < _jumlahBagian)
            return $"Baru ada {sekarang} bagian. Kamu butuh {_jumlahBagian} bagian sama besar, tebas lagi!";
        if (sekarang > _jumlahBagian)
            return $"Terlalu banyak, sudah ada {sekarang} bagian. Coba ulang dengan {_jumlahBagian} bagian.";

        return $"Jumlah bagiannya sudah {_jumlahBagian}, tetapi ukurannya belum sama besar. " +
               $"Setiap bagian harus sama, yaitu 1/{_jumlahBagian} lingkaran.";
    }

    /// <summary>Menghapus semua potongan (tombol Ulangi).</summary>
    public void Ulangi() => _sudutPotongan.Clear();

    private bool SudahAda(double sudut)
    {
        foreach (double s in _sudutPotongan)
        {
            double selisih = Math.Abs(s - sudut);
            selisih = Math.Min(selisih, 360 - selisih);
            if (selisih < SudutDuplikat) return true;
        }
        return false;
    }

    private static double HitungSudut(double dx, double dy) =>
        Normalisasi(Math.Atan2(dy, dx) * 180.0 / Math.PI);

    private static double Normalisasi(double derajat) => ((derajat % 360) + 360) % 360;
}