using System.Globalization;
using System.Linq;

namespace MathNinja.Logika;

public class SesiPermainan
{
    private readonly List<Soal> daftarSoal;
    private int indeksSoal;

    public string NamaPemain { get; }
    public LevelPermainan Level { get; }
    public StatusPermainan Status { get; private set; }

    public int Skor { get; private set; }
    public int JumlahBenar { get; private set; }

    public Soal? SoalSaatIni =>
        indeksSoal < daftarSoal.Count
            ? daftarSoal[indeksSoal]
            : null;

    public SesiPermainan(
        string namaPemain,
        LevelPermainan level,
        IEnumerable<Soal> soal)
    {
        if (string.IsNullOrWhiteSpace(namaPemain))
            throw new ArgumentException("Nama pemain harus diisi.", nameof(namaPemain));

        ArgumentNullException.ThrowIfNull(level);

        var semuaSoal = soal?.ToList();
        if (semuaSoal == null || semuaSoal.Count == 0)
            throw new ArgumentException("Daftar soal tidak boleh kosong.", nameof(soal));

        NamaPemain = namaPemain;
        Level = level;

        daftarSoal = semuaSoal
            .Where(s => s.Level == level.Tingkat)
            .ToList();

        if (daftarSoal.Count == 0)
            throw new ArgumentException("Tidak ada soal untuk level ini.", nameof(soal));

        indeksSoal = 0;
        Skor = 0;
        JumlahBenar = 0;
        Status = StatusPermainan.BelumDimulai;
    }

    // Memulai permainan
    public void Mulai()
    {
        if (Status != StatusPermainan.BelumDimulai)
            throw new InvalidOperationException("Permainan sudah dimulai.");

        Status = StatusPermainan.MenungguSlicing;
    }

    // Dipanggil ketika pemain berhasil slicing buah
    public void SelesaikanSlicing()
    {
        if (Status != StatusPermainan.MenungguSlicing)
            throw new InvalidOperationException("Belum waktunya slicing.");

        Status = StatusPermainan.MenampilkanRumus;
    }

    // Melanjutkan dari rumus menuju soal
    public void MulaiMenjawabSoal()
    {
        if (Status != StatusPermainan.MenampilkanRumus)
            throw new InvalidOperationException("Rumus belum ditampilkan.");

        Status = StatusPermainan.MenjawabSoal;
    }

    // Memeriksa jawaban pemain (mendukung pecahan "1/2" maupun angka)
    public HasilJawaban Jawab(string jawaban)
    {
        if (Status != StatusPermainan.MenjawabSoal)
            throw new InvalidOperationException("Belum waktunya menjawab.");

        Soal soal = SoalSaatIni!;

        if (soal.CekJawaban(jawaban))
        {
            JumlahBenar++;
            Skor += 10;
            indeksSoal++;

            Status = indeksSoal >= daftarSoal.Count
                ? StatusPermainan.Selesai
                : StatusPermainan.MenungguSlicing;

            return new HasilJawaban(
                true,
                "Jawaban benar! Lanjut ke soal berikutnya.",
                null
            );
        }

        return new HasilJawaban(
            false,
            "Jawaban salah. Pelajari pembahasannya!",
            soal.Pembahasan
        );
    }

    public HasilJawaban Jawab(decimal jawaban) =>
        Jawab(jawaban.ToString(CultureInfo.InvariantCulture));
}

// Hasil pemeriksaan jawaban
public record HasilJawaban(
    bool Benar,
    string Pesan,
    string? Pembahasan
);
