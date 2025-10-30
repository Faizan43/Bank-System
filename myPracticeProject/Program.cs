using System;

namespace myPracticeProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int ID = 1;
            Console.WriteLine("Welcome To Faizan Bank");
            Console.WriteLine("-----------------------");

            while (true) { 
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Print Statement");
                Console.WriteLine("5. Exit");
                Console.WriteLine("Choose an option:");
                int option = Convert.ToInt32(Console.ReadLine());
                Account account = new Account();
                if (option == 5)
                {
                    break;
                }
                else {                     
                    Console.WriteLine("You selected option " + option);
                    if (option == 1)
                    {
                        Console.WriteLine("Enter first name");
                        string fname = Console.ReadLine();
                        Console.WriteLine("Enter email");
                        string email = Console.ReadLine();
                        Customer customer = new Customer
                        {
                            ID = ID,
                            fname = fname,
                            email = email
                        };

                    }
                    else if (option == 2)
                    {
                        Console.WriteLine("Depositing Money...");
                        Console.WriteLine("Enter deposit amount:");
                        decimal amountVal = Convert.ToDecimal(Console.ReadLine());
                        account.Deposit(amountVal); // Example deposit amount

                    }
                    else if (option == 3)
                    {
                        Console.WriteLine("Withdrawing Money...");
                        Console.WriteLine("Enter withdraw amount:");
                        decimal amountVal = Convert.ToDecimal(Console.ReadLine());
                        account.Withdraw(amountVal);
                    }
                    else if (option == 4)
                    {
                        Console.WriteLine("Printing Statement...");
                        account.PrintStatement();
                    }
                    else
                    {
                        Console.WriteLine("Invalid Option. Please try again.");
                    }
                }
            }
        }
    }
}
