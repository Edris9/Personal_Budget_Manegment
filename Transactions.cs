using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Manegment
{
    internal class Transaction
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public string Date { get; set; }
        public string CreatedBy { get; set; }
        public int TransactionID { get; set; }

        public Transaction(string description, decimal amount, string category, string date, string createdBy)
        {
            Description = description;
            Amount = amount;
            Category = category;
            Date = date;
            CreatedBy = createdBy;
            Random rnd = new Random();
            TransactionID = rnd.Next(10, 100);
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{Description} | {Amount}kr | {Category} | {Date} | Skapad av: {CreatedBy} | Transaction ID : {TransactionID} ");
        }
    }
}
