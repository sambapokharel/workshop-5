public class Teacher
{
    public string? Name { get; set; }

    // This method can be overridden
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // This method cannot be overridden → use sealed
    public sealed void SalaryInfo()
    {
        Console.WriteLine("Salary cannot be modified.");
    }
}
