using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class SignUpMenu
    {
        public static void GetSignUpMenu(string error = "")
        {
            AccountController controllerInstance = AccountController.GetInstance();

            controllerInstance.ShowMainMenu("BiletBudka - Sign Up");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            string username = controllerInstance.GetUserInput("Please enter your username: ");

            if (username == null)
                return; // If Escaped, return to the main menu

            if (controllerInstance.UniqueUsername(username))
                controllerInstance.Error("This username is already taken", "signup");

            string password = controllerInstance.GetUserInput("Please enter your password: ");

            if (password == null)
                return;

            controllerInstance.SignUp(username, password);
            LogInMenu.GetLogInMenu();
        }
    }
}
