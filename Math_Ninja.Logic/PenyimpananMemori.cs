using System.Collections.Generic;

namespace MathNinja.Logika
{
    public class PenyimpananMemori : IPenyimpanan
    {
        private List<DataSkor> daftarSkor = new List<DataSkor>();
        public void Simpan(DataSkor data)
        {
            daftarSkor.Add(data);
        }
        public List<DataSkor> AmbilSemua()
        {
            return new List<DataSkor>(daftarSkor);
        }
    }
}