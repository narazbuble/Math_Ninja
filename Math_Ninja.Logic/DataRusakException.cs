namespace MathNinja.Logic
{
    public class DataRusakException : Exception
    {
        public DataRusakException(string pesan) : base(pesan){}
        
        public DataRusakException(string pesan, Exception innerException) : base(pesan, innerException){}
    }
}