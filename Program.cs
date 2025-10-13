using Personal_Budget_Manegment;
using Personal_Budget_Tracker;
using System.Security.Principal;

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
            {
                Console.WriteLine("Inloggning lyckades!");

                if (user.Rol == "Admin")
                {
                    Admin admin = new Admin(user.Username, "", user.Rol);
                    admin.AdminMenu();
                }
                else if (user.Rol == "Anställd")
                {
                    EmployeeUser employee = new EmployeeUser(user.Username, "", user.Rol);
                    employee.EmployeeMenu();
                }
            }
            else
            {
                Console.WriteLine("Fel användarnamn/lösenord!");
            }
            break;
        case "2":
            employeeManager.AddEmployee(); // declares a new user by create an account 
            break;

        case "3": // exit the program 
            return;
    }
}
  