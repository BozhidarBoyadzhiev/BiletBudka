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
        public void ShowManageAccounts()
        {
            ManageAccounts.GetManageAccounts();
        }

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

        public List<Account> GetAccountByName(string username)
        {
            return serviceInstance.GetAccountByName(username);
        }

        public List<Account> GetAccounts()
        {
            return serviceInstance.GetAccounts();
        }

        public void SignUp(string username, string password)
        {
            serviceInstance.CreateAccount(username, password);
        }
        public void DeleteAccount(string username)
        {
            serviceInstance.DeleteAccount(username);
        }

        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            serviceInstance.UpdateAccount(id, username, password, userlevel, deleted);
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

        public void BrowseUsers(List<Account> account, string message = "To update user's information press \"Enter\"\nTo delete user press \"Backspace\" \nPress \"Escape\" to go back")
        {
            AccountController acInstance = AccountController.GetInstance();

            ConsoleKey key;
            do
            {
                Console.Clear(); // Clear only the ticket section, not the entire console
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

                        if (account[selectedIndex].UserLevel != "user")
                        {
                            BrowseUsers(account, "You cannot delete another admin's account.\nPress any button to go back.");
                        }

                        Console.Write("Are you sure you want to delete this account? \nIf you want to delete this account press 'd' \nIf you want to reinstate an account press 'r' \nIf you want to cancel the deletion press any button\n");

                        ConsoleKeyInfo confirmation = Console.ReadKey(true);

                        if (confirmation.Key == ConsoleKey.D && account[selectedIndex].UserLevel == "user" && account[selectedIndex].Deleted == false)
                        {
                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has deleted an account with id: " + account[selectedIndex].Id);
                            DeleteAccount(account[selectedIndex].UserName);
                        }
                        else if (confirmation.Key == ConsoleKey.D && account[selectedIndex].UserLevel == "user" && account[selectedIndex].Deleted == true)
                            BrowseUsers(account, "You cannot delete a user's account when it's already deleted");
                        else if (confirmation.Key == ConsoleKey.R && account[selectedIndex].UserLevel == "user")
                        {
                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has reinstated an account with id: " + account[selectedIndex].Id);
                            serviceInstance.ReinstateAccount(account[selectedIndex].UserName);
                        }

                        scroll = 0;
                        break;
                    case ConsoleKey.Enter:
                        Console.Clear();
                        if (LogInMenu.userType == "admin" && account[selectedIndex].UserLevel == "admin")
                        {
                            scroll = 0;
                            BrowseUsers(account, "You cannot update another admin's account.");
                        }

                        string username = GetUserInput("Please enter the new username: ");

                        if (username == null)
                            return; // If Escaped, return to the main menu

                        else if (UniqueUsername(username))
                        {
                            scroll = 0;
                            BrowseUsers(account, "This username is already taken");
                        }

                        if (LogInMenu.userType == "superadmin")
                        {
                            string password = GetUserInput("Please enter the new password: ", isPassword: true);

                            if (password == null)
                                return; // If Escaped, return to the main menu

                            account[selectedIndex].Password = password;                            
                            
                            string userlevel = GetUserInput("Please enter \"user\" or \"admin\": ");

                            if (userlevel == null)
                                return; // If Escaped, return to the main menu


                            if (userlevel != "user" || userlevel != "admin")
                            {
                                scroll = 0;
                                BrowseUsers(account, "You can change the user only to user or admin!");
                            }

                            account[selectedIndex].UserLevel = userlevel;
                        }

                        if (IsEmpty(username, account[selectedIndex].Password) == true)
                        {
                            scroll = 0;
                            BrowseUsers(account, "You cannot leave an input empty!");
                        }

                        string confirm = GetUserInput("Enter your password to confirm or type \"cancel\": ", isPassword: true);

                        if (confirm == null)
                            return; // If Escaped, return to the main menu

                        else if (!CheckUnderThreeSymbols(username, account[selectedIndex].Password))
                        {
                            scroll = 0;
                            BrowseUsers(account, "Your input has to be longer than 3 symbols");
                        }

                        if (confirm != "cancel" && VerifyPassword(LogInMenu.userName, confirm))
                        {
                            account[selectedIndex].UserName = username;

                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has updated an account with id: " + account[selectedIndex].Id);
                            UpdateAccount(account[selectedIndex].Id, username, account[selectedIndex].Password, userlevel: account[selectedIndex].UserLevel);
                            BrowseUsers(account);
                        }
                        else
                            BrowseUsers(account, "Wrong password or you canceled the update process.");

                        scroll = 0;
                        break;

                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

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

            Console.SetCursorPosition(0, scroll);
        }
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
