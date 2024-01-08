using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class LogInMenu
    {
        public static void GetLogInMenu(string error = "")
        {
            AccountController controllerInstance = AccountController.GetInstance();
            Console.Clear();
            controllerInstance.ShowMainMenu("BiletBudka - Log In");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            string username = controllerInstance.GetUserInput("Please enter your username: ");

            if (username == null)
                return; // If Escaped, return to the main menu

            string password = controllerInstance.GetUserInput("Please enter your password: ");

            if (password == null)
                return; // If Escaped, return to the main menu

            if (!controllerInstance.VerifyPassword(username, password))
                controllerInstance.Error("Wrong credentials!", "login");
            else
                controllerInstance.ShowMainMenu(isLoggedIn: true);
        }
    }
}
