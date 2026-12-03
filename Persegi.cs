namespace MathNinja.Logic
{
    public class Persegi : IBangunDatar
    {
        public double Sisi {get; private set;}

        public Persegi(double sisi)
        {
            if (sisi <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sisi), "Sisi harus lebih dari 0.");
            }
            Sisi = sisi;
        }

        public double HitungLuas()
        {
            return Sisi * Sisi;
        }

        public double HitungKeliling()
        {
            return 4 * Sisi;
        }
    }
}