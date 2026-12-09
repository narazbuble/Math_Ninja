using System.Collections.Generic;

namespace MathNinja.Logika
{
    public interface IPenyimpanan
    {
        void Simpan(DataSkor data);
        List<DataSkor> AmbilSemua();
    }
}