namespace MathNinja.Core;

public class OnObjekTerpotong
{
    public event EventHandler? ObjekTerpotong;

    public void Trigger()
    {
        ObjekTerpotong?.Invoke(this, EventArgs.Empty);
    }
}