
namespace MathNinja.Core;

public class HasilPemain
{
    public string NamaPemain { get; }
    public int Skor { get; }
    public TimeSpan Waktu { get; }
    public int JumlahBenar { get; }

    public HasilPemain(
        string namaPemain,
        int skor,
        TimeSpan waktu,
        int jumlahBenar)
    {
        NamaPemain = namaPemain;
        Skor = skor;
        Waktu = waktu;
        JumlahBenar = jumlahBenar;
    }
}

public class PapanPeringkat
{
    private readonly List<HasilPemain> daftarHasil = new();

    public IReadOnlyList<HasilPemain> DaftarPeringkat =>
        daftarHasil
            .OrderByDescending(h => h.Skor)
            .ThenBy(h => h.Waktu)
            .ToList();

    public void TambahHasil(HasilPemain hasil)
    {
        if (hasil == null)
            throw new ArgumentNullException(nameof(hasil));

        if (string.IsNullOrWhiteSpace(hasil.NamaPemain))
            throw new InputKosongException(
                "Nama pemain tidak boleh kosong.");

        daftarHasil.Add(hasil);
    }

    public int DapatkanPeringkat(HasilPemain hasil)
    {
        int peringkat = 1;

        foreach (var pemain in DaftarPeringkat)
        {
            if (ReferenceEquals(pemain, hasil))
                return peringkat;

            peringkat++;
        }

        return 0;
    }
}
