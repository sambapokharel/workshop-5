public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }  // unique field for motorcycle

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}
