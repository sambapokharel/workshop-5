class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car car = new Car
        {
            Brand = "Toyota",
            Speed = 120,
            Seats = 5
        };

        Console.WriteLine("--- Car Info ---");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Motorcycle object
        Motorcycle moto = new Motorcycle
        {
            Brand = "Yamaha",
            Speed = 90,
            HasCarrier = true
        };

        Console.WriteLine("--- Motorcycle Info ---");
        moto.Start();
        moto.DisplayInfo();
        moto.Stop();
    }
}
