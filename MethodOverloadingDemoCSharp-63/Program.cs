namespace MethodOverloadingDemoCSharp_63;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        // Console.WriteLine(true);
        // Console.WriteLine(13);
        // Console.WriteLine(2.5);
        // Console.WriteLine();

        //var sum = Add(2, 2, 2);
        
        Greet("Seth");
        Greet("John", "Smith");
        Greet();
    }

    public static int Add(int numOne, int numTwo)
    {
        return numOne + numTwo;
    }

    public static decimal Add(decimal numOne, decimal numTwo)
    {
        return numOne + numTwo;
    }

    public static int Add(int numOne, int numTwo, int numThree)
    {
        return numOne + numTwo + numThree;
    }

    public static void Greet(string firstName)
    {
        Console.WriteLine($"Hello, {firstName}!");
    }

    public static void Greet(string firstName, string lastName)
    {
        Console.WriteLine($"Hello, {firstName} {lastName}!");
    }

    public static void Greet()
    {
        Console.WriteLine("Hello!");
    }
}
