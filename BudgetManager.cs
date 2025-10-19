using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
namespace Personal_Budget_Manegment
{
    // BudgetManager class - manages all transactions in the system
    // Contains the list of transactions and methods to manipulate them
    internal class BudgetManager
    {
        // Static list to store all transactions (shared across all instances)
        private static List<Transaction> transactions = new List<Transaction>();

        // Create a new transaction by getting input from user
        // Returns a Transaction object with all details filled in
        private static decimal budget = 0; // Budget set by admin

        // Admin sets the budget
        public void SetBudget()
        {
            Console.WriteLine("Ange budget:");
            budget = decimal.Parse(Console.ReadLine());
            Console.WriteLine($"Budget satt till: {budget}kr");
            Console.WriteLine("------------------------------------------");
        }

        // Show current budget and balance
        public void ShowBudgetStatus()
        {
            decimal balance = CalculateBalance();
            decimal spent = 0;

            // Calculate only expenses (negative amounts)
            foreach (Transaction t in transactions)
            {
                if (t.Amount < 0)
                    spent += Math.Abs(t.Amount); // Add absolute value
            }

            Console.WriteLine($"Budget: {budget}kr");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Använt (utgifter): {spent}kr");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Kvar: {budget - spent}kr");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Total balans (inkomst - utgift): {balance}kr");
            Console.WriteLine("------------------------------------------");
        }

        public Transaction CreateTransaction(string createdBy)
        {
            Console.WriteLine("Är detta inkomst eller utgift?\n1 - Inkomst\n2 - Utgift");
            string type = Console.ReadLine();

            Console.WriteLine("Ange beskrivning:");
            string description = Console.ReadLine();

            Console.WriteLine("Ange belopp:");
            decimal amount = decimal.Parse(Console.ReadLine());

            // Make negative if expense
            if (type == "2")
                amount = -amount;

            Console.WriteLine("Ange kategori (Mat, Transport, Hyra, Inkomst):");
            string category = Console.ReadLine();

            Console.WriteLine("Ange datum (YYYY-MM-DD):");
            string date = Console.ReadLine();

            return new Transaction(description, amount, category, date, createdBy);
        }

        // Add a transaction to the list
        public void AddTransaction(Transaction transaction)
        {
            transactions.Add(transaction);
            Console.WriteLine("Transaktion tillagd!");
        }

        // Display all transactions by calling ShowInfo() on each
        public void ShowAll()
        {
            Console.WriteLine("Alla transaktioner:");
            Console.WriteLine("------------------------------------------");
            foreach (Transaction ta in transactions)
            {
                ta.ShowInfo();// Display each transaction's details
            }
        }

        // Remove a transaction from the list by ID
        public void RemoveTransaction()
        {
            Console.WriteLine("Ange transactions ID för att radera: ");
            int GetTId = Convert.ToInt32(Console.ReadLine());
            Transaction TransactionToRemove = null; // Variable to store found transaction
            foreach (Transaction ta in transactions) // Search for transaction with matching ID
            {
                if(ta.TransactionID == GetTId)
                {
                    TransactionToRemove = ta; // Transaction found
                    break;// Exit loop
                }
            }
            if (TransactionToRemove != null)// Remove if found, otherwise show error
            {
                transactions.Remove(TransactionToRemove);
                Console.WriteLine("Transaction borttagen ! ");
                Console.WriteLine("------------------------------------------");
            }
            else
            {
                Console.WriteLine("Transaction finns inte. ");
                Console.WriteLine("------------------------------------------");
            }
        }

        public void EditTransaction() // Edit an existing transaction's details
        {
            Console.WriteLine("Ange Transaction ID att redigera:");
            int id = int.Parse(Console.ReadLine());

            Transaction transactionToEdit = null;// Variable to store found transaction
            foreach (Transaction t in transactions)// Search for transaction with matching ID
            {
                if (t.TransactionID == id)
                {
                    transactionToEdit = t; // Transaction found
                    break;// Exit loop
                }
            }

            if (transactionToEdit != null)
            {
                // Display menu for what to edit
                Console.WriteLine("Vad vill du ändra?\n1-Beskrivning\n2-Belopp\n3-Kategori\n4-Datum");
                string input = Console.ReadLine();

                switch (input)// Update selected property
                {
                    case "1":
                        Console.Write("Ny beskrivning: ");
                        transactionToEdit.Description = Console.ReadLine();
                        break;
                    case "2": // Edit amount
                        Console.WriteLine("Är detta inkomst eller utgift?\n1 - Inkomst\n2 - Utgift");
                        string type = Console.ReadLine();

                        Console.WriteLine("Nytt belopp:");
                        decimal newAmount = decimal.Parse(Console.ReadLine());

                        // Make negative if expense
                        if (type == "2")
                            newAmount = -newAmount;

                        transactionToEdit.Amount = newAmount;
                        break;
                    case "3":
                        Console.WriteLine("Ny kategori:");
                        transactionToEdit.Category = Console.ReadLine();
                        break;
                    case "4":
                        Console.WriteLine("Ny datum");
                        transactionToEdit.Date = Console.ReadLine();
                        break;


                }
                Console.WriteLine("Transaktion uppdaterad!");
                Console.WriteLine("------------------------------------------");
            }
            else
            {
                Console.WriteLine("Transaktion finns inte!");
            }
        }

        // Calculate total balance by summing all transaction amounts
        // Positive amounts = income, negative amounts = expenses
        public decimal CalculateBalance()
        {
            decimal balance = 0;
            foreach (Transaction t in transactions)// Sum all transaction amounts
            {
                balance += t.Amount;
            }
            return balance;// Return total balance
        }
    }
}