namespace MathNinja.Core;

public class OnLevelSelesai
{
    public event EventHandler? LevelSelesai;

    public void Trigger()
    {
        LevelSelesai?.Invoke(this, EventArgs.Empty);
    }
}