using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personal_Budget_Tracker
{
    internal class EmployeeManager
    {
        // we make a list for our UserBas 
        private static List<UserBas> users = new List<UserBas>();

        // A metod to save our created user
        // vi call our metods from UserBas into this metod 
        // whit add funktion save we those users


        public void EmployeeManagerMenu()
        {
            while (true)
            {
                Console.WriteLine("1 - Add Employee\n2 - Remove Employee\n3 - Show Users\n 4 - Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": AddEmployee(); break;
                    case "2": RemoveEmployee(); break;
                    case "3": ShowUsers(); break;
                    case "4": return;
                }
            }
        }
        public void AddEmployee()
        {
            UserBas temp = new UserBas("", "", "");
            UserBas newUser = temp.CreateAccount();
            users.Add(newUser);
        }

        // Remove user from list by the admin
        public void RemoveEmployee()
        {
            Console.WriteLine("Ange användare namn för att tabort: ");
            string Username = Console.ReadLine();
            UserBas UserToRemove = null;

            foreach (UserBas user in users)
            {
                if(user.Username == Username)
                {
                    UserToRemove = user;
                    break;
                }

            }
            if (Username != null)
            {
                users.Remove(UserToRemove);
                Console.WriteLine("Användare borttagen !");

            }
            else
            {
                Console.WriteLine("Användaren finns inte.");
            }
        }

        public void ShowUsers()
        {
            foreach (UserBas user in users) { Console.WriteLine(user.Username); }
        }

        public void BackToMenue()
        {
            return;
        }

        // if user want to login 
        // among those users this metod check if user name and password match 
        // if it do return this user from list
        public UserBas ValidateCredentials(string username, string password)
        {
            foreach (var user in users)
            {
                if (user.Login(username, password))
                    return user;
            }
            return null;
        }




    }
}
