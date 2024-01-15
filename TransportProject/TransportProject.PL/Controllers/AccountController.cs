using System;
using System.Collections.Generic;
using TransportProject.BLL.Services;
using TransportProject.PL.Views;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Controllers
{
    public class AccountController : IAccountController
    {
        private static AccountController instance = null;
        private static AccountService serviceInstance = AccountService.GetInstance();
        private static ActivityLogController aLogInstance = ActivityLogController.GetInstance();
        private int selectedIndex = 0;
        private int scroll = 0;

        public static AccountController GetInstance()
        {
            if (instance == null)
            {
                instance = new AccountController();
            }

            return instance;
        }

        private AccountController() { }

        // Display the login menu
        public void ShowLoginMenu()
        {
            LogInMenu.GetLogInMenu();
        }

        // Display the sign-up menu
        public void ShowSignUpMenu()
        {
            SignUpMenu.GetSignUpMenu();
        }

        // Display the main menu
        public void ShowMainMenu(string title = "BiletBudka")
        {
            MainMenu.ShowMainMenu(title);
        }

        // Display the manage accounts menu
        public void ShowManageAccounts()
        {
            ManageAccounts.GetManageAccounts();
        }

        // Get user input (including password input)
        public string GetUserInput(string prompt, bool isPassword = false)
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

                    if (isPassword)
                        Console.Write("*");
                    else
                        Console.Write(keyInfo.KeyChar);
                }
            }
        }

        // Check if a username is unique
        public bool UniqueUsername(string username)
        {
            return serviceInstance.UniqueUsername(username);
        }

        // Verify user password
        public bool VerifyPassword(string username, string password)
        {
            return serviceInstance.VerifyPassword(username, password);
        }

        // Check if the account is deleted
        public bool IsDeleted(string username)
        {
            return serviceInstance.IsDeleted(username);
        }

        // Check if username and password are empty
        public bool IsEmpty(string username, string password)
        {
            return serviceInstance.IsEmpty(username, password);
        }

        // Check if username and password have at least three symbols
        public bool CheckUnderThreeSymbols(string username, string password)
        {
            return serviceInstance.CheckUnderThreeSymbols(username, password);
        }

        // Get an account by username
        public List<Account> GetAccountByName(string username)
        {
            return serviceInstance.GetAccountByName(username);
        }

        // Get all accounts
        public List<Account> GetAccounts()
        {
            return serviceInstance.GetAccounts();
        }

        // Create a new account
        public void SignUp(string username, string password)
        {
            serviceInstance.CreateAccount(username, password);
        }

        // Delete an account
        public void DeleteAccount(string username)
        {
            serviceInstance.DeleteAccount(username);
        }

        // Update an account
        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            serviceInstance.UpdateAccount(id, username, password, userlevel, deleted);
        }

        // Display an error message based on the context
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

        // Browse and manage users (update or delete)
        public void BrowseUsers(List<Account> account, string message = "To update user's information press \"Enter\"\nTo delete user press \"Backspace\"\nIf you want to reinstate an account press 'r'  \nPress \"Escape\" to go back")
        {
            scroll = 0;
            selectedIndex = 0;
            AccountController acInstance = AccountController.GetInstance();

            ConsoleKey key;
            do
            {
                Console.Clear();
                DisplayTickets(selectedIndex, account, message);

                key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = Math.Max(0, selectedIndex - 1);
                        scroll -= 8;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = Math.Min(account.Count - 1, selectedIndex + 1);
                        scroll += 8;
                        break;
                    case ConsoleKey.Backspace:
                        Console.Clear();
                        DeleteUser(account);
                        scroll = 0;
                        break;
                    case ConsoleKey.R:
                        ReinstateUser(account);
                        break;
                    case ConsoleKey.Enter:
                        Console.Clear();
                        UpdateUserInfo(account);
                        scroll = 0;
                        break;

                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        // Delete user
        private void DeleteUser(List<Account> account)
        {
            if (LogInMenu.userType == "admin" && (account[selectedIndex].UserLevel == "admin" || account[selectedIndex].UserLevel == "superadmin"))
            {
                BrowseUsers(account, "You cannot delete another admin's account.");
            }

            if (LogInMenu.userType == "superadmin" && account[selectedIndex].UserLevel == "superadmin")
            {
                BrowseUsers(account, "You cannot delete another super admin's account.");
            }

            Console.Write("Are you sure you want to delete this account? \nIf you want to delete this account press 'd' \nIf you want to cancel the deletion press any button\n");

            ConsoleKeyInfo confirmation = Console.ReadKey(true);

            if (confirmation.Key == ConsoleKey.D && account[selectedIndex].UserLevel == "user" && account[selectedIndex].Deleted == false)
            {
                aLogInstance.CreateActivity(LogInMenu.userId, "Admin has deleted an account with id: " + account[selectedIndex].Id);
                DeleteAccount(account[selectedIndex].UserName);
            }
            else if (confirmation.Key == ConsoleKey.D && account[selectedIndex].UserLevel == "user" && account[selectedIndex].Deleted == true)
                BrowseUsers(account, "You cannot delete a user's account when it's already deleted");
        }

        // Reinstate user information
        private void ReinstateUser(List<Account> accounts)
        {
            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has reinstated an account with id: " + accounts[selectedIndex].Id);
            serviceInstance.ReinstateAccount(accounts[selectedIndex].UserName);
        }

        // Update user information
        private void UpdateUserInfo(List<Account> accounts)
        {
            Console.Clear();
            Console.WriteLine("Leave empty if you want to have the same username");
            string username = GetUserInput("Please enter the new username: ");

            if (username == null)
                return; // If Escaped, return to the main menu

            if (username == "")
                username = accounts[selectedIndex].UserName;

            else if (UniqueUsername(username))
            {
                BrowseUsers(accounts, "This username is already taken");
                return;
            }

            if (LogInMenu.userType == "superadmin")
            {
                Console.WriteLine("Leave empty if you want to have the same password");
                string password = GetUserInput("Please enter the new password: ", isPassword: true);

                if (password == null)
                    return;

                if (password == "")
                    password = accounts[selectedIndex].Password;

                accounts[selectedIndex].Password = password;

                string userlevel = GetUserInput("Please enter \"user\" or \"admin\": ");

                if (userlevel == null)
                    return; // If Escaped, return to the main menu

                if (userlevel != "user" && userlevel != "admin")
                {
                    BrowseUsers(accounts, "You can change the user only to user or admin!");
                    return;
                }

                accounts[selectedIndex].UserLevel = userlevel;
            }

            string confirm = GetUserInput("Enter your password to confirm or type \"cancel\": ", isPassword: true);

            if (confirm == null)
                return; // If Escaped, return to the main menu

            if (IsEmpty(accounts[selectedIndex].UserName, accounts[selectedIndex].Password))
            {
                BrowseUsers(accounts, "You cannot leave the password input empty!");
                return;
            }
            else if (!CheckUnderThreeSymbols(username, accounts[selectedIndex].Password))
            {
                BrowseUsers(accounts, "Your input has to be longer than 3 symbols");
                return;
            }

            if (confirm != "cancel" && VerifyPassword(LogInMenu.userName, confirm))
            {
                accounts[selectedIndex].UserName = username;

                aLogInstance.CreateActivity(LogInMenu.userId, "Admin has updated an account with id: " + accounts[selectedIndex].Id);
                UpdateAccount(accounts[selectedIndex].Id, username, accounts[selectedIndex].Password, userlevel: accounts[selectedIndex].UserLevel);
                BrowseUsers(accounts);
            }
            else
                BrowseUsers(accounts, "Wrong password or you canceled the update process.");
        }

        // Display user information
        private void DisplayTickets(int selectedIdx, List<Account> account, string message = "To update user's information press \"Enter\"\nTo delete user press \"Backspace\" \nPress \"Escape\" to go back")
        {
            Console.WriteLine(message);

            int visibleTicketCount = Math.Min(Console.WindowHeight - 5, account.Count);
            int halfVisibleCount = visibleTicketCount / 2;

            int startIdx = Math.Max(0, selectedIdx - halfVisibleCount);
            int endIdx = Math.Min(startIdx + visibleTicketCount, account.Count);

            for (int i = startIdx; i < endIdx; i++)
            {
                if (i == selectedIdx)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                DisplayUser(account[i]);
                Console.ForegroundColor = ConsoleColor.White;
            }

            if (scroll < 0)
                scroll = 0;
            else if (scroll > visibleTicketCount * 7)
                scroll = visibleTicketCount * 7;

            Console.SetCursorPosition(0, scroll);
        }

        // Display user information in a formatted manner
        public void DisplayUser(Account account)
        {
            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine($"║ Id: {account.Id,-26} ║");
            Console.WriteLine($"║ Username: {account.UserName,-20} ║");
            Console.WriteLine($"║ Password:   ***************    ║");
            Console.WriteLine($"║ User Level:   {account.UserLevel,-13}    ║");
            Console.WriteLine($"║ Is the account deleted:    {(account.Deleted ? "Yes" : "No"),-3} ║");
            Console.WriteLine("╚════════════════════════════════╝");
        }
    }
}