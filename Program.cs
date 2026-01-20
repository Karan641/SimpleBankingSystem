using System;

class Program
{
    // Global variable to store account balance
    // Used globally so all methods can access and modify the same balance
    static decimal balance = 0;

    static void Main(string[] args)
    {
        // Main menu loop keeps the program running until user exits
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Simple Banking System ===");
            Console.WriteLine("1. Deposit Money");
            Console.WriteLine("2. Withdraw Money");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            // Switch-case controls program flow based on user choice
            switch (choice)
            {
                case 1:
                    Deposit(); // Calls deposit function
                    break;
                case 2:
                    Withdraw(); // Calls withdraw function
                    break;
                case 3:
                    CheckBalance(); // Calls balance check function
                    break;
                case 4:
                    Console.WriteLine("Thank you for using the Banking System!");
                    return; // Ends the program
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    // Function to deposit money into the account
    static void Deposit()
    {
        Console.Write("Enter amount to deposit: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        // Validation to prevent negative deposits
        if (amount > 0)
        {
            balance += amount; // Adds amount to balance
            Console.WriteLine("Amount deposited successfully.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    // Function to withdraw money from the account
    static void Withdraw()
    {
        Console.Write("Enter amount to withdraw: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        // Checks if balance is sufficient
        if (amount > 0 && amount <= balance)
        {
            balance -= amount; // Deducts amount from balance
            Console.WriteLine("Withdrawal successful.");
        }
        else
        {
            Console.WriteLine("Invalid or insufficient balance.");
        }
    }

    // Function to display current balance
    static void CheckBalance()
    {
        Console.WriteLine($"Your current balance is: {balance}");
    }
}
