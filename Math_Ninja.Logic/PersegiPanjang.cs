namespace MathNinja.Logika
{
    public class PersegiPanjang : IBangunDatar
    {
        public double Panjang { get; private set; }
        public double Lebar { get; private set; }

        public PersegiPanjang (double panjang, double lebar)
        {
            if (panjang <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(panjang),  "Panjang harus lebih dari 0.");
            }
            if (lebar <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lebar),  "Lebar harus lebih dari 0.");
            }
            
            Panjang = panjang;
            Lebar = lebar;
        }

        public double HitungLuas()
        {
            return Panjang * Lebar;
        }

        public double HitungKeliling()
        {
            return 2 * (Panjang + Lebar);
        }

        public string TampilkanRumus()
        {
            return "Luas = panjang x lebar, Keliling = 2 x (panjang + lebar)";
        }
    }
}