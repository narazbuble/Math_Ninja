namespace MathNinja.Core;

public class InputKosongException : Exception
{
    public InputKosongException()
        : base("Input tidak boleh kosong.")
    {
    }

    public InputKosongException(string pesan)
        : base(pesan)
    {
    }
}