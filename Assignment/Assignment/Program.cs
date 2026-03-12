using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banking_system
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public string AccountHolderName { get; private set; }
        protected double Balance { get; set; }
        public BankAccount(string accountNumber, string accountHolderName, double initialBalance)
        {
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            Balance = initialBalance;
        }

        public virtual void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"{amount:C} deposited to {AccountNumber}.Balance: {Balance:C}");
            }
            else
            {
                Console.WriteLine("Deposit amount greater than zero.");
            }
        }
        public virtual void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"{amount:C} withdrawn from {AccountNumber}. New Balance: {Balance:C}");
            }
            else
            {
                Console.WriteLine("Insufficient funds or invalid amount.");
            }
        }
        public virtual void DisplayAccountDetails()
        {
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Account Holder: {AccountHolderName}");
            Console.WriteLine($"Balance: {Balance:C}");
        }
    }
    public class SavingsAccount : BankAccount
    {
        public double InterestRate { get; private set; }

        public SavingsAccount(string accountNumber, string accountHolderName, double initialBalance, double interestRate)
            : base(accountNumber, accountHolderName, initialBalance)
        {
            InterestRate = interestRate;
        }

        public double CalculateInterest()
        {
            return Balance * InterestRate / 100;
        }

        public override void DisplayAccountDetails()
        {
            base.DisplayAccountDetails();
            Console.WriteLine($"Interest Rate: {InterestRate}%");
        }
    }
    public class CurrentAccount : BankAccount
    {
        public double OverdraftLimit { get; private set; }

        public CurrentAccount(string accountNumber, string accountHolderName, double initialBalance, double overdraftLimit)
            : base(accountNumber, accountHolderName, initialBalance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance + OverdraftLimit)
            {
                Balance -= amount;
                Console.WriteLine($"{amount:C} withdrawn from {AccountNumber}. New Balance: {Balance:C}");
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded or invalid amount.");
            }
        }

        public override void DisplayAccountDetails()
        {
            base.DisplayAccountDetails();
            Console.WriteLine($"Overdraft Limit: {OverdraftLimit:C}");
        }
    }
    internal class Program

    {
        static void Main(string[] args)
        {
            var accounts = new List<BankAccount>
            {
                new SavingsAccount("PKR1200", "Maryam", 2000, 10),
                new SavingsAccount("PKR1500", "Areesha", 15000, 3.3),
                new CurrentAccount("PKR2000", "Samra", 1000, 2000),
                new CurrentAccount("PKR2500", "Haseeb", 3000, 2500)
            };

            accounts[0].Deposit(500);
            accounts[1].Withdraw(300);
            SavingsAccount savingsAccount = accounts[0] as SavingsAccount;
            if (savingsAccount != null)
            {
                Console.WriteLine($"Interest earned: {savingsAccount.CalculateInterest():C}");
            }

            accounts[2].Withdraw(700);
            CurrentAccount currentAccount = accounts[3] as CurrentAccount;
            if (currentAccount != null)
            {
                currentAccount.Withdraw(2000);
            }
            Console.WriteLine("\nAccount Details:");
            foreach (var account in accounts)
            {
                account.DisplayAccountDetails();
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}



