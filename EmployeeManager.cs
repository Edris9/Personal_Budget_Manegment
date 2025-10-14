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

        // Employee Manager Menu - for managing user accounts (admin only)
        // Allows admin to: add new employees, remove employees, view all users
        public void EmployeeManagerMenu()
        {
            while (true)// Loop until admin chooses to exit (option 4)
            {
                Console.WriteLine("1 - Add Employee\n2 - Remove Employee\n3 - Show Users\n 4 - Avsluta");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1": AddEmployee(); break;// Create new user account
                    case "2": RemoveEmployee(); break;// Remove user by username
                    case "3": ShowUsers(); break; // Display all registered users
                    case "4": return;// Exit to admin menu
                }
            }
        }

        // Add new employee to the system
        // Creates a UserBas object, calls CreateAccount() to get user input,
        // then adds the new user to the users list
        public void AddEmployee()
        {
            UserBas temp = new UserBas("", "", "");// Temporary object to access CreateAccount method
            UserBas newUser = temp.CreateAccount();// Get user input and create new user
            users.Add(newUser); // Add to the users list
        }

        // Remove an employee from the system by username
        // Searches through the users list and removes the matching user
        public void RemoveEmployee()
        {
            Console.WriteLine("Ange användare namn för att tabort: ");
            string Username = Console.ReadLine();
            UserBas UserToRemove = null;// Variable to store found user
            // Loop through all users to find matching username
            foreach (UserBas user in users)
            {
                if(user.Username == Username)
                {
                    UserToRemove = user;// User found
                    break;// Exit loop early
                }

            }
            if (Username != null)// Check if user was found and remove
            {
                users.Remove(UserToRemove); // Remove from list
                Console.WriteLine("Användare borttagen !");

            }
            else
            {
                Console.WriteLine("Användaren finns inte.");
            }
        }

        public void ShowUsers()
        {
            // for every user in list, we show them all 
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
