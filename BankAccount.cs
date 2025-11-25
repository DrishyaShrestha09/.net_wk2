using System;
namespace ConsoleApp1
{
    public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Public property for AccountNumber
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property for Balance
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Balance cannot be zero or negative.");
            }
            else
            {
                balance = value;
            }
        }
    }

    // Constructor to set account number and initial balance
    public BankAccount(string accNo, double initialBalance)
    {
        accountNumber = accNo;
        Balance = initialBalance; 
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than zero.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}

}