using System;

class BankAccount
{
    public string AccountHolder;
    public double Balance;

    // Constructor
    public BankAccount(string name, double balance)
    {
        AccountHolder = name;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine(AccountHolder + " deposited " + amount);
    }

    public void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine(AccountHolder + " withdrew " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient Balance!");
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine(AccountHolder + " Balance: " + Balance);
    }
}

class Program
{
    static void Main()
    {
        Random r = new Random();

        BankAccount acc1 = new BankAccount("Alice", r.Next(1000, 5000));
        BankAccount acc2 = new BankAccount("Bob", r.Next(1000, 5000));

        Console.WriteLine("Initial Balances");
        acc1.ShowBalance();
        acc2.ShowBalance();

        for (int round = 1; round <= 3; round++)
        {
            Console.WriteLine("\nRound " + round);

            Console.WriteLine("1. Deposit  2. Withdraw");
            
            // Account 1 turn
            Console.WriteLine("\n" + acc1.AccountHolder + " turn:");
            int choice = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (choice == 1)
                acc1.Deposit(amount);
            else
                acc1.Withdraw(amount);

            // Account 2 turn
            Console.WriteLine("\n" + acc2.AccountHolder + " turn:");
            choice = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter amount: ");
            amount = Convert.ToDouble(Console.ReadLine());

            if (choice == 1)
                acc2.Deposit(amount);
            else
                acc2.Withdraw(amount);

            acc1.ShowBalance();
            acc2.ShowBalance();
        }

        Console.WriteLine("\nFinal Result");

        if (acc1.Balance > acc2.Balance)
            Console.WriteLine(acc1.AccountHolder + " wins!");
        else if (acc2.Balance > acc1.Balance)
            Console.WriteLine(acc2.AccountHolder + " wins!");
        else
            Console.WriteLine("It's a tie!");
    }
}
