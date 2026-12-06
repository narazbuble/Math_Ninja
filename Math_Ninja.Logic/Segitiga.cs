namespace MathNinja.Logika
{
    public class Segitiga : IBangunDatar
    {
        public double Alas { get; private set; }
        public double Tinggi { get; private set; }
        public double SisiA { get; private set; }
        public double SisiB { get; private set; }
        public double SisiC { get; private set; }

        public Segitiga (double alas, double tinggi, double sisi1, double sisi2, double sisi3)
        {
            if (alas <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(alas),  "Alas harus lebih dari 0.");
            }
            if (tinggi <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tinggi),  "Tinggi harus lebih dari 0.");
            }
            if (sisi1 <= 0 || sisi2 <= 0 || sisi3 <= 0)
            {
                throw new ArgumentException("Sisi harus lebih dari 0.");
            }
            if (sisi1 + sisi2 <= sisi3 ||
                sisi1 + sisi3 <= sisi2 ||
                sisi2 + sisi3 <= sisi1)
            {
                throw new ArgumentException("Sisi tidak membentuk segitiga.");
            }

            Alas = alas;
            Tinggi = tinggi;
            SisiA = sisi1;
            SisiB = sisi2;
            SisiC = sisi3;
        }

        public double HitungLuas()
        {
            return (Alas * Tinggi)/2;
        }

        public double HitungKeliling()
        {
            return SisiA + SisiB + SisiC;
        }

        public string TampilkanRumus()
        {
            return "Luas = (alas x tinggi) / 2, Keliling = sisi A + sisi B + sisi C";
        }
    }
}