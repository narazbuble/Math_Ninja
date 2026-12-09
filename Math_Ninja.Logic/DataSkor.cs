namespace MathNinja.Logika
{
    public class DataSkor
    {
        public string NamaPemain { get; set; }
        public string Level { get; set; }
        public int Skor { get; set; }
        public double WaktuPenyelesaian { get; set; }

        public DataSkor(string namaPemain, string level, int skor, double waktuPenyelesaian)
        {
            NamaPemain = namaPemain;
            Level = level;
            Skor = skor;
            WaktuPenyelesaian = waktuPenyelesaian;
        }
    }
}