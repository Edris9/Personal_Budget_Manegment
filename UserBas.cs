using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Personal_Budget_Tracker
{
    internal class UserBas
    {
        public string Username { get; set; } // deffine  properties the user with name, password and roll
        private string Password { get; set; }
        public string Rol { get; set; }

        // Construtor 
        public UserBas(string username, string password, string rol)
        {
            Username = username;
            Password = password;
            Rol = rol;
        }

        // metod from our last lesson about conditions (if and else), it was our homework and I just 
        // copy it and implemented here in my assingment 
        // I use RegularEX or RegEx for this metod 
        public bool CheckPasswordStrength(string password)
        {

            bool CheckPasswod = false;


            int poang = 0;
            if (password.Length >= 8) poang++;
            if (Regex.IsMatch(password, @"[A-Z]")) poang++;
            if (Regex.IsMatch(password, @"[a-z]")) poang++;
            if (Regex.IsMatch(password, @"[0-9]")) poang++;
            if (Regex.IsMatch(password, @"[^a-zA-Z0-9]")) poang++;


            Console.WriteLine();
            string styrka = poang <= 2 ? "SVAGT" : poang <= 4 ? "MODERAT" : "STARKT";
            ConsoleColor farg = poang <= 2 ? ConsoleColor.Red : poang <= 4 ? ConsoleColor.Yellow : ConsoleColor.Green;

            if (poang <= 2)
            {
                Console.WriteLine("Password är svag, skriv starkare...");
                CheckPasswod = false;
            }
            else
            {
                CheckPasswod = true;
            }

            Console.ForegroundColor = farg;
            Console.WriteLine($"Lösenordsstyrka: {styrka}");
            Console.ResetColor();

            return CheckPasswod;
        }

        //  Read the inputs, and fills the propertis and returns new UserBas
        public UserBas CreateAccount()
        {
            Console.WriteLine("Ange ditt användarnamn:");
            string namn = Console.ReadLine();

            string password;
            do
            {
                Console.WriteLine("Ange ditt lösenord: ");
                password = Console.ReadLine();
            } while (!CheckPasswordStrength(password));

            Console.WriteLine("Välj roll:\n1 - Admin\n2 - Anställd ");
            string val = Console.ReadLine();
            string rol = val == "1" ? "Admin" : "Anställd";

            return new UserBas(namn, password, rol);
        }

        // Check if username and password if they match 
        public bool Login(string username, string password)
        {
            return Username == username && Password == password;
        }


        // Move common methods to UserBase!
        // DRY principle
        public void ShowSaldo() { }
        public void ExitApp()
        {
            return;
        }
    }

}
