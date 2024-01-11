using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class ActivityLogMenu
    {
        // Method to display the activity log menu
        public static void GetActivityLog()
        {
            Console.Clear();

            Console.WriteLine("To go back press any button");

            // Call the private method to display the activity log
            DisplayActivityLog();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            MainMenu.NavBar();

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                MainMenu.ShowMainMenu();
            }
            else
            {
                MainMenu.ShowMainMenu();
            }
        }

        // Private method to display the activity log using the ActivityLogController
        private static void DisplayActivityLog()
        {
            ActivityLogController alInstance = ActivityLogController.GetInstance();
            alInstance.DisplayActivityLog();
        }
    }
}
