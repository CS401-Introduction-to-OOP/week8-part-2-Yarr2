namespace Week8;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        if (IsOpen) Console.WriteLine($"Network - {Name} is already opened");
        else
        {
            Console.WriteLine($"Network - {Name} was opened");
            IsOpen = true;
        }
    }
    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"Network - {Name} was closed");
            IsOpen = false;
            return;
        }
        Console.WriteLine($"Network - {Name} is not opened");
        
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine($"Diagnostic message : Network - {Name} was closed without any errors");
    }
}