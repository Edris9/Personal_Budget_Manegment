using Personal_Budget_Manegment;
using Personal_Budget_Tracker;
using System.Security.Principal;

// Main program entry point
// Create EmployeeManager instance to handle user management
EmployeeManager employeeManager = new EmployeeManager();

// Main menu loop - displays initial options for user
// Provides: login, account creation, and exit options
while (true)
{
    Console.WriteLine("1 - Logga in\n2 - Create account\n3 - Avsluta");
    string Input = Console.ReadLine();

    // Variables for storing username and password input
    string username, password;   // Declares two variables that are used in both case "1" and case "2".

    switch (Input)
    {
        case "1": // Login
            Console.Write("Username: ");
            username = Console.ReadLine();
            Console.Write("Password: ");
            password = Console.ReadLine();
            // Validate credentials through EmployeeManager
            UserBas user = employeeManager.ValidateCredentials(username, password); // calling the metod from EM to check if user exist ! 
            if (user != null) // Login successful
            {
                Console.WriteLine("Inloggning lyckades!");

                if (user.Rol == "Admin") // Check user role and display appropriate menu
                {
                    // Create Admin object and show admin menu
                    Admin admin = new Admin(user.Username, "", user.Rol);
                    admin.AdminMenu();
                }
                else if (user.Rol == "Anställd")// Changed from "Anställd" to match CreateAccount
                {
                    // Create EmployeeUser object and show employee menu
                    EmployeeUser employee = new EmployeeUser(user.Username, "", user.Rol);
                    employee.EmployeeMenu();
                }
            }
            else// Login failed
            {
                Console.WriteLine("Fel användarnamn/lösenord!");
            }
            break;
        case "2":// Create new account
            employeeManager.AddEmployee(); // Create new user through EmployeeManager
            break;

        case "3": // exit the program 
            return;
    }
}
  