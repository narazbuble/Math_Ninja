using System.Collections.Generic;

namespace MathNinja.Logic
{
    public interface IPenyimpanan
    {
        void Simpan(DataSkor data);
        List<DataSkor> AmbilSemua();
    }
}