using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
namespace Personal_Budget_Manegment
{
    internal class BudgetManager
    {
        private static List<Transaction> transactions = new List<Transaction>();

        public Transaction CreateTransaction(string createdBy)
        {
            Console.WriteLine("Ange beskrivning:");
            string description = Console.ReadLine();

            Console.WriteLine("Ange belopp (positivt = inkomst, negativt = utgift):");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Ange kategori (Mat, Transport, Hyra, Inkomst):");
            string category = Console.ReadLine();

            Console.WriteLine("Ange datum (YYYY-MM-DD):");
            string date = Console.ReadLine();

            return new Transaction(description, amount, category, date, createdBy);
        }


        public void AddTransaction(Transaction transaction)
        {
            transactions.Add(transaction);
            Console.WriteLine("Transaktion tillagd!");
        }

        public void ShowAll()
        {
            Console.WriteLine("Alla transaktioner:");
            foreach (Transaction ta in transactions)
            {
                ta.ShowInfo();
            }
        }

        public void RemoveTransaction(Transaction transaction)
        {
            Console.WriteLine("Ange transactions ID för att radera: ");
            int GetTId = Convert.ToInt32(Console.ReadLine());
            Transaction TransactionToRemove = null;
            foreach (Transaction ta in transactions)
            {
                if(ta.TransactionID == GetTId)
                {
                    TransactionToRemove = ta;
                    break;
                }
            }
            if (TransactionToRemove != null)
            {
                transactions.Remove(TransactionToRemove);
                Console.WriteLine("Transaction borttagen ! ");
            }
            else
            {
                Console.WriteLine("Transaction finns inte. ");
            }
        }

        public void EditTransaction()
        {
            Console.WriteLine("Ange Transaction ID att redigera:");
            int id = int.Parse(Console.ReadLine());

            Transaction transactionToEdit = null;
            foreach (Transaction t in transactions)
            {
                if (t.TransactionID == id)
                {
                    transactionToEdit = t;
                    break;
                }
            }

            if (transactionToEdit != null)
            {
                Console.WriteLine("Vad vill du ändra?\n1-Beskrivning\n2-Belopp\n3-Kategori\n4-Datum");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Ny beskrivning: ");
                        transactionToEdit.Description = Console.ReadLine();
                        break;
                    case "2":
                        Console.WriteLine("Nytt belopp:");
                        transactionToEdit.Amount = decimal.Parse(Console.ReadLine());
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
            }
            else
            {
                Console.WriteLine("Transaktion finns inte!");
            }
        }
        
        public decimal CalculateBalance()
        {
            decimal balance = 0;
            foreach (Transaction t in transactions)
            {
                balance += t.Amount;
            }
            return balance;
        }
    }
}