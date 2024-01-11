using System.Data.SqlTypes;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class LogInMenu
    {
        // Properties to store user information
        public static string userName { get; set; }
        public static int userId { get; set; }
        public static string userType { get; set; }
        public static bool userSession { get; set; }

        // Method to display the login menu
        public static void GetLogInMenu(string error = "")
        {
            // Get instances of controllers needed
            AccountController controllerInstance = AccountController.GetInstance();
            ActivityLogController aLogInstance = ActivityLogController.GetInstance();

            // Get the current date and time
            DateTime currentDateTime = DateTime.Now;
            SqlDateTime sqlDateTime = new SqlDateTime(currentDateTime);

            // Clear the console
            Console.Clear();

            // Show the main menu header
            controllerInstance.ShowMainMenu("BiletBudka - Log In");

            // Display error message if any
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            // Get user input for username
            string username = controllerInstance.GetUserInput("Please enter your username: ");

            // If username input is null, return to the main menu
            if (username == null)
                return;

            // Get user input for password
            string password = controllerInstance.GetUserInput("Please enter your password: ", isPassword: true);

            // If password input is null, return to the main menu
            if (password == null)
                return;

            // Check if username and password input are not empty
            if (controllerInstance.IsEmpty(username, password) == true)
            {
                controllerInstance.Error("Username/password input is required", "login");
            }
            // Verify username and password
            else if (!controllerInstance.VerifyPassword(username, password))
            {
                controllerInstance.Error("Wrong credentials!", "login");
            }
            // Check if the account has been deleted
            else if (controllerInstance.IsDeleted(username) == true)
            {
                controllerInstance.Error("This account has been deleted.", "login");
            }
            // If all checks pass, set user session information and log the activity
            else
            {
                userSession = true;

                foreach (var field in controllerInstance.GetAccountByName(username))
                {
                    userId = field.Id;
                    userName = field.UserName;
                    userType = field.UserLevel;
                }

                // Log the login activity
                aLogInstance.CreateActivity(userId, "User has logged");

                // Show the main menu
                controllerInstance.ShowMainMenu();
            }
        }
    }
}