using System.Security.Principal;

namespace Personal_Budget_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        // we call our employeer klass here insted of userbas cuz we deffine or userbas into the employee class 
        // we dont need to duplicate our classes into the Program.cs 
        {
            EmployeeManager employeeManager = new EmployeeManager();


            // short view for user to know what to do in begening ! 
            while (true)
            {
                Console.WriteLine("1 - Logga in\n2 - Create account\n3 - Avsluta");
                string Input = Console.ReadLine();

                string username, password;   // Declares two variables that are used in both case "1" and case "2".

                switch (Input)
                {
                    case "1":
                        Console.Write("Username: ");
                        username = Console.ReadLine();
                        Console.Write("Password: ");
                        password = Console.ReadLine();
                        UserBas user = employeeManager.ValidateCredentials(username, password); // calling the metod from EM to check if user exist ! 
                        if (user != null)
                            Console.WriteLine("Inloggning lyckades!");
                        else
                            Console.WriteLine("Fel användarnamn/lösenord!");
                        break;
                    case "2":
                        employeeManager.AddEmployee(); // declares a new user by create an account 
                        break;

                    case "3": // exit the program 
                        return;
                }
            }
        }
    }
}
