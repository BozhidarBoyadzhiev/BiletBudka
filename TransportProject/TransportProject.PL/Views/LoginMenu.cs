using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class LogInMenu
    {
        public static string userName { get; set; }
        public static int userId { get; set; }
        public static string userType { get; set; }
        public static bool userSession { get; set; }

        public static void GetLogInMenu(string error = "")
        {
            AccountController controllerInstance = AccountController.GetInstance();
            ActivityLogController aLogInstance = ActivityLogController.GetInstance();

            DateTime currentDateTime = DateTime.Now;
            SqlDateTime sqlDateTime = new SqlDateTime(currentDateTime);

            Console.Clear();

            controllerInstance.ShowMainMenu("BiletBudka - Log In");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            string username = controllerInstance.GetUserInput("Please enter your username: ");

            if (username == null)
                return; // If Escaped, return to the main menu

            string password = controllerInstance.GetUserInput("Please enter your password: ", isPassword: true);

            if (password == null)
                return; // If Escaped, return to the main menu

            if (controllerInstance.IsEmpty(username, password) == true)
                controllerInstance.Error("Username/password input is required", "login");
            else if (!controllerInstance.VerifyPassword(username, password))
                controllerInstance.Error("Wrong credentials!", "login");
            else if (controllerInstance.IsDeleted(username) == true)
                controllerInstance.Error("This account has been deleted.", "login");
            else
            {
                userSession = true;

                foreach(var field in controllerInstance.GetAccountByName(username))
                {
                    userId = field.Id;
                    userName = field.UserName;
                    userType = field.UserLevel;
                }

                //aLogInstance.CreateActivity(userId, "User has logged");
                controllerInstance.ShowMainMenu();
            }
        }
    }
}
