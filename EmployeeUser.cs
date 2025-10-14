using Personal_Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Personal_Budget_Manegment
{
    // EmployeeUser class - represents a regular employee user
    // Inherits from UserBas (gets Username, Password, Rol properties)
    internal class EmployeeUser : UserBas
    {
        // BudgetManager instance for handling transactions
        private BudgetManager budgetManager = new BudgetManager();

        // Constructor - calls base class constructor to set user properties
        public EmployeeUser(string username, string password, string rol) : base(username, password, rol)
        {

        }

        // Employee menu - displays options for regular employees
        // Provides access to: add transactions, view transactions, check balance
        public void EmployeeMenu()
        {
            Console.WriteLine("Hej " + Username + " status as: " + Rol);
            while (true) // Loop until employee chooses to exit (option 4)

            {
                Console.WriteLine("1 - Lägg till transaktion\n2 - Visa transaction\n3 - Visa saldo\n4 - Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": AddTransactions(); break;      // Add new transaction              
                    case "2": ShowTransactions(); break; // View all transactions
                    case "3": ShowSaldo(); break;// Show total balance
                    case "4": return;// Exit to main menu
                }
            }
        }

        // Add a new transaction
        // Creates transaction with employee's username, then adds it to the system
        public void AddTransactions()
        {
            Transaction newTransaction = budgetManager.CreateTransaction(this.Username);
            budgetManager.AddTransaction(newTransaction);

        }

        // Display all transactions by calling BudgetManager
        public void ShowTransactions() // Calculate and display the total balance (sum of all transactions)
        {
            budgetManager.ShowAll(); 
        }
        
        public void ShowSaldo()
        {
            decimal saldo = budgetManager.CalculateBalance();// Get total from BudgetManager
            Console.WriteLine($"Totalt saldo: {saldo}kr");
        }
    }
}
