using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace myPracticeProject
{
    public class Account
    {
        public int accountNumber { get; set; }
        public Customer customer { get; set; }
        public static decimal Balance { get; set; }

        public List<Transaction> Transactions = new();

        public void Deposit(decimal amount)
        {
            Balance += amount;
            Transactions.Add(new Transaction
            {
                TransactionType = "Deposit",
                Amount = amount,
                Date = DateTime.Now
            });
            Console.WriteLine($"Deposited {amount}. New balance is {Balance}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient funds!");
                return;
            }
            Balance -= amount;
            Transactions.Add(new Transaction
            {
                TransactionType = "Withdraw",
                Amount = amount,
                Date = DateTime.Now
            });
            Console.WriteLine($"Withdrew {amount}. New balance is {Balance}");
        }

        public void PrintStatement()
        {
            Console.WriteLine("Transaction Statement:");
            foreach (var transaction in Transactions)
            {
                Console.WriteLine($"{transaction.Date}: {transaction.TransactionType} of {transaction.Amount}");
            }
            Console.WriteLine($"Current Balance: {Balance}");
        }
    }
}
