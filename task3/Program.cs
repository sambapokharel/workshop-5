class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();

        // Call all overloaded methods
        p.Print("Hello Polymorphism!");
        p.Print(123);
        p.Print("Repeated Message", 3);

        Console.ReadLine();
    }
}
