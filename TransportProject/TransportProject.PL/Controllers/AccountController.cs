using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.BLL.Services;
using TransportProject.PL.Views;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Controllers
{
    public class AccountController
    {
        private static AccountController instance = null;
        private static AccountService serviceInstance = AccountService.GetInstance();

        public static AccountController GetInstance()
        {
            if (instance == null)
            {
                instance = new AccountController();
            }

            return instance;
        }

        private AccountController() { }

        public void ShowLoginMenu()
        {
            LogInMenu.GetLogInMenu();
        }
        public void ShowSignUpMenu()
        {
            SignUpMenu.GetSignUpMenu();
        }
        public void ShowMainMenu(string title = "BiletBudka")
        {
            MainMenu.ShowMainMenu(title);
        }

        public string GetUserInput(string prompt)
        {

            Console.Write(prompt);
            string input = "";

            while (true)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine(); // Move to the next line after escaping
                    instance.ShowMainMenu("BiletBudka");
                    return null; // Return null to indicate escaping input
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine(); // Move to the next line after Enter
                    return input;
                }
                else if (keyInfo.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input = input.Substring(0, input.Length - 1);
                    Console.Write("\b \b"); // Erase the character visually
                }
                else if (!char.IsControl(keyInfo.KeyChar))
                {
                    input += keyInfo.KeyChar;
                    Console.Write(keyInfo.KeyChar); // Display character typed
                }
            }
        }

        public bool UniqueUsername(string username)
        {
            return AccountService.UniqueUsername(username);
        }

        public bool VerifyPassword(string username, string password)
        {
            return AccountService.VerifyPassword(username, password);
        }

        public bool IsDeleted(string username)
        {
            return AccountService.IsDeleted(username);
        }

        public bool IsEmpty(string username, string password)
        {
            return AccountService.IsEmpty(username, password);
        }

        public bool CheckUnderThreeSymbols(string username, string password)
        {
            return AccountService.CheckUnderThreeSymbols(username, password);
        }

        public List<Account> GetAccount(string username)
        {
            return serviceInstance.GetAccount(username);
        }

        public void SignUp(string username, string password)
        {
            serviceInstance.CreateAccount(username, password);
        }
        public void DeleteAccount(string username)
        {
            serviceInstance.DeleteAccount(username);
        }

        public void Error(string errorType, string whereFrom)
        {
            switch (whereFrom)
            {
                case "signup":
                    SignUpMenu.GetSignUpMenu(errorType);
                    break;
                case "login":
                    LogInMenu.GetLogInMenu(errorType);
                    break;
                case "profile":
                    ProfileMenu.GetProfileMenu(errorType);
                    break;

            }
        }
    }
}
