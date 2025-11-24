class Program
{
    static void Main(string[] args)
    {
        // Creating object of BankAccount
        BankAccount account = new BankAccount("ACC12345", 500);

        // Display account number
        Console.WriteLine("Account Number: " + account.AccountNumber);

        // Deposit
        account.Deposit(300);

        // Withdraw
        account.Withdraw(200);

        // Print remaining balance
        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}
