using System;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class SignUpMenu
    {
        // Display the sign-up menu
        public static void GetSignUpMenu(string error = "")
        {
            AccountController controllerInstance = AccountController.GetInstance();

            // Display the main menu with the sign-up title
            controllerInstance.ShowMainMenu("BiletBudka - Sign Up");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            // Prompt the user for a username
            string username = controllerInstance.GetUserInput("Please enter your username: ");

            if (username == null)
                return;

            // Check if the username is unique
            if (controllerInstance.UniqueUsername(username))
                controllerInstance.Error("This username is already taken", "signup");

            // Prompt the user for a password
            string password = controllerInstance.GetUserInput("Please enter your password: ", isPassword: true);

            if (password == null)
                return;

            // Check if both username and password are not empty and meet length requirements
            if (controllerInstance.IsEmpty(username, password) == true)
                controllerInstance.Error("Username/password input is required", "signup");
            else if (!controllerInstance.CheckUnderThreeSymbols(username, password))
                controllerInstance.Error("Username/password input has to be more than 3 symbols", "signup");

            // Sign up the user, then navigate to the login menu
            controllerInstance.SignUp(username, password);
            LogInMenu.GetLogInMenu();
        }
    }
}