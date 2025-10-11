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
        public void AddEmployee()
        {
            UserBas temp = new UserBas("", "", "");
            UserBas newUser = temp.CreateAccount();
            users.Add(newUser);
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
