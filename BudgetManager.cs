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

        public void ShowAllTransaction(Transaction transaction)
        {
            Console.WriteLine("Alla transactioner: ");
            foreach(Transaction t in transactions)
            {
                t.ShowInfo();
            }
        }
    }
}