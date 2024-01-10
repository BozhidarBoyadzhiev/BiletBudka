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
                return;

            if (controllerInstance.UniqueUsername(username))
                controllerInstance.Error("This username is already taken", "signup");

            string password = controllerInstance.GetUserInput("Please enter your password: ", isPassword: true);

            if (password == null)
                return;

            if (controllerInstance.IsEmpty(username, password) == true)
                controllerInstance.Error("Username/password input is required", "signup");
            else if (!controllerInstance.CheckUnderThreeSymbols(username, password))
                controllerInstance.Error("Username/password input has to be more than 3 symbols", "signup");

            controllerInstance.SignUp(username, password);
            LogInMenu.GetLogInMenu();
        }
    }
}
