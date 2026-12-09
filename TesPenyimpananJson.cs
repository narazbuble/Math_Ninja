namespace MathNinja.Logika
{
    public class TesPenyimpanan
    {
        public static void Jalankan()
        {
            string lokasi = "tes_skor.json";

            using (PenyimpananJson penyimpanan = new PenyimpananJson(lokasi))
            {
                DataSkor skor = new DataSkor(
                    "Pemain1",
                    "Easy",
                    100,
                    60
                );

                penyimpanan.Simpan(skor);

                List<DataSkor> hasil = penyimpanan.AmbilSemua();

                Console.WriteLine($"Nama: {hasil[0].NamaPemain}");
                Console.WriteLine($"Skor: {hasil[0].Skor}");
            }
        }
    }
}