namespace MathNinja.Logic
{
    public class Segitiga : IBangunDatar
    {
        public double Alas { get; set; }
        public double Tinggi { get; set; }
        public double SisiB { get; set; }
        public double SisiC { get; set; }

        public Segitiga(
            double alas,
            double tinggi,
            double sisiB,
            double sisiC)
        {
            if (alas <= 0 || tinggi <= 0 ||
                sisiB <= 0 || sisiC <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    "Semua ukuran harus lebih dari 0.");
            }

            if (alas + sisiB <= sisiC ||
                alas + sisiC <= sisiB ||
                sisiB + sisiC <= alas)
            {
                throw new ArgumentException(
                    "Panjang sisi tidak membentuk segitiga yang valid.");
            }

            Alas = alas;
            Tinggi = tinggi;
            SisiB = sisiB;
            SisiC = sisiC;
        }

        public double HitungLuas()
        {
            return 0.5 * Alas * Tinggi;
        }

        public double HitungKeliling()
        {
            return Alas + SisiB + SisiC;
        }
    }
}
