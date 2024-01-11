using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class ProfileMenu
    {
        // Display the user's profile menu
        public static void GetProfileMenu(string error = "")
        {
            BoughtTicketController btInstance = BoughtTicketController.GetInstance();

            // If there's no error, browse the bought tickets
            if (error == "")
            {
                btInstance.BrowseTickets();
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            // Wait for a key press, clear the console, display the main menu navigation bar, and handle the menu option
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            Console.Clear();
            MainMenu.NavBar();
            MainMenu.HandleMenuOption(keyInfo.KeyChar);
        }
    }
}