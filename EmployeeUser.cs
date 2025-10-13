using Personal_Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Manegment
{
    internal class EmployeeUser : UserBas
    {
        public EmployeeUser(string username, string password, string rol) : base(username, password, rol)
        {

        }

        public void EmployeeMenu()
        {
            Console.WriteLine("Hej " + Username + " status as: " + Rol);
            while (true)

            {
                Console.WriteLine("1 - Lägg till transaktion\n2 - Redigera transaktion\n3 - Visa saldo\n4 - Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {

                    case "1": AddTransactions(); break;
                    case "2": EditeTransactions(); break;
                    case "3": ShowSaldo(); break;
                    case "4": return;
                }
            }
        }
     
        public void AddTransactions()
        {

        }

        public void EditeTransactions()
        {

        }
    }
}
