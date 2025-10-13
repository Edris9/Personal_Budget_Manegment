using Personal_Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Manegment
{
    internal class Admin : UserBas
    {
        public Admin(string username, string password, string rol) : base(username, password, rol)
        {
            
        }

        EmployeeManager employeeManager = new EmployeeManager();
        BudgetManager BudgetManager = new BudgetManager();

        public void AdminMenu()
        {
            Console.WriteLine("Hej " + Username + " status as: " + Rol);
            while (true)
            {
                Console.WriteLine("1- Visa transaktioner\n2- Visa saldo\n3- Ta bort\n4- Employee Manager Menu\n5- Redigera transaktion\n6- Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": ShowTransactions(); break;
                    case "2": ShowSaldo(); break;
                    case "3": RemoveTransactions(); break;
                    case "4": employeeManager.EmployeeManagerMenu(); break;
                    case "5": BudgetManager.EditTransaction(); break;
                    case "6": return;
                }
            }
        }

        public void ShowTransactions()
        {
            Console.WriteLine("under process");

        }
        public void RemoveTransactions()
        {
            Console.WriteLine("under process");

        }


        public void UpdateTransactions()
        {
            Console.WriteLine("under process");
        }

        public void ShowSaldo()
        {
            Console.WriteLine("Under process");
        }

       
    }
}
