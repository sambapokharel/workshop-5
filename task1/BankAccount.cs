public class BankAccount
{
    private string accountNumber;
    private double balance;

    // Constructor
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;

        if (initialBalance > 0)
            this.balance = initialBalance;
        else
            this.balance = 0;
    }

    // Public Property (Only Get)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public Property (Get only, Set private)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
        }
    }

    // Deposit Method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount!");
        }
    }

    // Withdraw Method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount!");
        }
    }
}
