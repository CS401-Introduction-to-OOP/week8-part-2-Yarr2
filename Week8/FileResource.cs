namespace Week8;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name)
    {
    }
    public override void Open()
    {
        if (IsOpen) Console.WriteLine($"File - {Name} is already opened");
        else
        {
            Console.WriteLine($"File - {Name} was opened");
            IsOpen = true;
        }
    }
    public override void Close()
    {
        if (IsOpen)
        {
            Console.WriteLine($"File - {Name} was closed");
            IsOpen = false;
            return;
        }
        Console.WriteLine($"File - {Name} is not opened");
        
    }
    public void Dispose()
    {
        Close();
        Console.WriteLine($"Diagnostic message : File - {Name} was closed without any errors");
    }
}