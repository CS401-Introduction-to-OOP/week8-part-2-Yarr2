namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
        object b = a;
        int c = (int)b;
        
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);

        b = 15;
        
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
        
        // As a and c are value types their value does not change depending on b, if c was reference it would change
    }
}