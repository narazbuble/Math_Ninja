
using MathNinja.Core;

namespace MathNinja.UI;

public class UIHasil
{
    public void TampilkanHasil(
        HasilPemain hasil,
        int peringkat)
    {
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("       HASIL PERMAINAN");
        Console.WriteLine("================================");

        Console.WriteLine(
            $"Nama Pemain : {hasil.NamaPemain}");

        Console.WriteLine(
            $"Skor        : {hasil.Skor}");

        Console.WriteLine(
            $"Jawaban Benar : {hasil.JumlahBenar}");

        Console.WriteLine(
            $"Waktu       : {hasil.Waktu:mm\\:ss}");

        Console.WriteLine(
            $"Peringkat   : {peringkat}");

        Console.WriteLine("================================");
        Console.WriteLine("Selamat! Terima kasih sudah bermain.");
    }

    public void TampilkanPapanPeringkat(
        PapanPeringkat papan)
    {
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("         PAPAN PERINGKAT");
        Console.WriteLine("================================");

        int nomor = 1;

        foreach (var pemain in papan.DaftarPeringkat)
        {
            Console.WriteLine(
                $"{nomor}. {pemain.NamaPemain} | " +
                $"Skor: {pemain.Skor} | " +
                $"Waktu: {pemain.Waktu:mm\\:ss}"
            );

            nomor++;
        }

        Console.WriteLine("================================");
    }
}
