namespace Week8;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        Console.WriteLine($"File - {Name} was opened");
    }
    public override void Close()
    {
        Console.WriteLine($"File - {Name} was closed");
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine($"File - {Name} was closed without any errors");
    }
}