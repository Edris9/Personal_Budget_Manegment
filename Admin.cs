using Personal_Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Manegment
{
    // innheriet from UserBas
    internal class Admin : UserBas
    {
        //  base constructor, 
        public Admin(string username, string password, string rol) : base(username, password, rol)
        {
            
        }

        // we call our instans from other class, therfor we need to use metods here.
        EmployeeManager employeeManager = new EmployeeManager();
        BudgetManager BudgetManager = new BudgetManager();

        // if user are admin we have a menu for it.
        public void AdminMenu()
        {
            //// Provides access to: view all transactions, check balance, remove/edit transactions, manage employees

            Console.WriteLine("Hej " + Username + " Som: " + Rol);
            Console.WriteLine("------------------------------------------");
            while (true) // Loop until admin chooses to exit (option 6)
            {
                Console.WriteLine("1-Visa transaktioner\n2-Visa saldo\n3-Ta bort\n4-Employee Manager\n5-Redigera\n6-Sätt budget\n7-Visa budgetstatus\n8-Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": BudgetManager.ShowAll(); break;// Display all transactions
                    case "2":// Calculate and show total balance
                        decimal saldo = BudgetManager.CalculateBalance();
                        Console.WriteLine($"Totalt saldo: {saldo}kr");
                        Console.WriteLine("------------------------------------------");
                        break;

                    case "3": BudgetManager.RemoveTransaction(); break;// Remove a transaction by ID
                    case "4": employeeManager.EmployeeManagerMenu(); break;// Manage employees
                    case "5": BudgetManager.EditTransaction(); break;// Edit existing transaction
                    case "6": BudgetManager.SetBudget(); break;
                    case "7": BudgetManager.ShowBudgetStatus(); break;
                    case "8": return;// Exit to main menu
                }
            }
        }
    }
}
