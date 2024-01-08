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
        public static void Menu()
        {
            
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                      BiletBudka                                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║      1. Sign Up           2. Log In              3. Browse             4. Exit       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝");

        }
        public static void ShowMainMenu()
        {
            AccountController controllerInstance = AccountController.GetInstance();
            Console.Clear();
            MainMenu.Menu();

            ConsoleKeyInfo keyInfo;
            keyInfo = Console.ReadKey(intercept: true);

            switch (keyInfo.Key)
            {
                case ConsoleKey.D1:
                    controllerInstance.ShowSignUpMenu();
                    break;
                case ConsoleKey.D2:
                    controllerInstance.ShowLoginMenu();
                    break;
                case ConsoleKey.D3:
                    //controllerInstance.BrowseTickets();
                    break;
                case ConsoleKey.D4:
                    break;
                default:
                    Console.WriteLine("\nInvalid option. Please try again.");
                    break;
            }
        }
    }
}
