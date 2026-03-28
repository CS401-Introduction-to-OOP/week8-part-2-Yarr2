namespace Week8;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        Console.WriteLine($"Network - {Name} was opened");
    }
    public override void Close()
    {
        Console.WriteLine($"Network - {Name} was closed");
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine($"Network - {Name} was closed without any errors");
    }
}