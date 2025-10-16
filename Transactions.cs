using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Manegment
{
    // Transaction class - represents a single income or expense transaction
    internal class Transaction
    {
        // Properties for transaction details
        public string Description { get; set; }// What the transaction is for
        public decimal Amount { get; set; }// Amount (positive = income, negative = expense)
        public string Category { get; set; }// Category 
        public string Date { get; set; } // Date of transaction 
        public string CreatedBy { get; set; }// Username of who created the transaction
        public int TransactionID { get; set; }// Unique ID for identifying transaction

        // Constructor - creates a new transaction with all required information
        public Transaction(string description, decimal amount, string category, string date, string createdBy)
        {
            Description = description;
            Amount = amount;
            Category = category;
            Date = date;
            CreatedBy = createdBy;
            Random rnd = new Random(); // Generate random ID between 10-99 for this transaction
            TransactionID = rnd.Next(10, 100);
        }

        // Display all transaction information in a formatted string
        public void ShowInfo()
        {
            Console.WriteLine($"{Description} | {Amount}kr | {Category} | {Date} | Skapad av: {CreatedBy} | Transaction ID : {TransactionID} ");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------");
        }
    }
}
