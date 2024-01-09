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
        public static void ShowMainMenu(string title = "BiletBudka", bool isLoggedIn = false)
        {
            Console.Clear();

            if (isLoggedIn) title = "Welcome " + LogInMenu.userLogged + " to BiletBudka";

            int titleLength = title.Length;
            int totalLength = 121; // Total length of the menu box

            int spacesBefore = (totalLength - titleLength - 38) / 2; // Calculate spaces before title
            int spacesAfter = totalLength - titleLength - 38 - spacesBefore; // Calculate spaces after title

            string spaces = new string(' ', spacesBefore);

            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║{spaces} {title} {new string(' ', spacesAfter)} ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                              To go back press \"Escape\"                               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            if (isLoggedIn)
                Console.WriteLine("║   1. My Tickets        2. Delete my account        3. Browse          4. Log Out     ║");
            else
                Console.WriteLine("║      1. Sign Up           2. Log In              3. Browse             4. Exit       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝");

            AccountController accountControllerInstance = AccountController.GetInstance();
            TicketController ticketControllerInstance = TicketController.GetInstance();

            if (title == "BiletBudka" || title == "Wecome " + LogInMenu.userLogged + " to BiletBudka")
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                switch (keyInfo.KeyChar)
                {
                    case '1':
                        if (isLoggedIn) Console.WriteLine("Logged"); //accountControllerInstance.Profile();
                        else accountControllerInstance.ShowSignUpMenu();
                        break;
                    case '2':
                        if (isLoggedIn)
                        {
                            accountControllerInstance.DeleteAccount(LogInMenu.userLogged);
                            ShowMainMenu(isLoggedIn: false);
                        }
                        else accountControllerInstance.ShowLoginMenu();
                        break;
                    case '3':
                        ticketControllerInstance.ShowBrowseMenu();
                        break;
                    case '4':
                        if (isLoggedIn) ShowMainMenu(isLoggedIn: false);
                        else break;
                        break;
                    default:
                        if (isLoggedIn) ShowMainMenu(isLoggedIn: true);
                        else ShowMainMenu(isLoggedIn: false);
                        break;
                }
            }
        }
    }
}
