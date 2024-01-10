using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class MainMenu
    {
        public static void NavBar(string title = "BiletBudka")
        {
            Console.ForegroundColor = ConsoleColor.White;
            int titleLength = title.Length;
            if (LogInMenu.userSession && LogInMenu.userType == "admin") titleLength = $"Welcome to Admin Panel".Length;
            else if (LogInMenu.userSession) titleLength = $"Welcome {LogInMenu.userName} to BiletBudka".Length;
            

            int totalLength = 121; // Total length of the menu box

            int spacesBefore = (totalLength - titleLength - 38) / 2; // Calculate spaces before title
            int spacesAfter = totalLength - titleLength - 38 - spacesBefore; // Calculate spaces after title

            string spaces = new string(' ', spacesBefore);

            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
            if (LogInMenu.userSession && LogInMenu.userType == "admin") Console.WriteLine($"║{spaces} Welcome to Admin Panel  {new string(' ', spacesAfter - 1)} ║");
            else if (LogInMenu.userSession) Console.WriteLine($"║{spaces} Welcome {LogInMenu.userName} to BiletBudka  {new string(' ', spacesAfter - 1)} ║");
            else Console.WriteLine($"║{spaces} {title} {new string(' ', spacesAfter)} ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                              To go back press \"Escape\"                               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            if (LogInMenu.userSession && LogInMenu.userType == "admin")
                Console.WriteLine("║   1. Manage Accounts      2. Manage Tickets      3. Activit Log       4. Log Out     ║");
            else if (LogInMenu.userSession)
                Console.WriteLine("║   1. My Tickets        2. Delete my account        3. Browse          4. Log Out     ║");
            else
                Console.WriteLine("║      1. Sign Up           2. Log In              3. Browse             4. Exit       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝");
        }
        public static void HandleMenuOption(char option)
        {
            AccountController accountControllerInstance = AccountController.GetInstance();
            TicketController ticketControllerInstance = TicketController.GetInstance();
            ManageTickets mTicketsControllerInstance = ManageTickets.GetInstance();

            switch (option)
            {
                case '1':
                    if (LogInMenu.userSession && LogInMenu.userType == "admin")
                        accountControllerInstance.ShowManageAccounts();
                    else if (LogInMenu.userSession) ticketControllerInstance.ShowProfileMenu();
                    else accountControllerInstance.ShowSignUpMenu();
                    break;
                case '2':
                    if (LogInMenu.userSession && LogInMenu.userType == "admin")
                        mTicketsControllerInstance.ShowManageTickets();
                    else if (LogInMenu.userSession)
                    {
                        Console.Write("Are you sure you want to delete your account? \nIf you want to delete your account press 'y' \nIf you want to cancel the deletion press any button\n");
                        ConsoleKeyInfo confirmation = Console.ReadKey(true);

                        if (confirmation.Key == ConsoleKey.Y)
                        {
                            accountControllerInstance.DeleteAccount(LogInMenu.userName);
                            LogInMenu.userSession = false;
                            LogInMenu.userName = "";
                        }

                        ShowMainMenu();
                    }
                    else accountControllerInstance.ShowLoginMenu();
                    break;
                case '3':
                    if (LogInMenu.userSession && LogInMenu.userType == "admin")
                        ;
                    ticketControllerInstance.ShowBrowseMenu();
                    break;
                case '4':
                    if (LogInMenu.userSession)
                    {
                        LogInMenu.userSession = false;
                        ShowMainMenu();
                    }
                    System.Environment.Exit(0);
                    break;
                default:
                    ShowMainMenu();
                    break;
            }
        }

        public static void ShowMainMenu(string title = "BiletBudka")
        {
            Console.Clear();
            NavBar(title);

            if (title == "BiletBudka")
            {
                
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                HandleMenuOption(keyInfo.KeyChar);
            }
        }
    }
}
