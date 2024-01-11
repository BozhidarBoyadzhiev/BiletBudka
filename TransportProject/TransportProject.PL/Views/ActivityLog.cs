using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.DAL.Models;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class ActivityLogMenu
    {
        public static void GetActivityLog() 
        {
            ActivityLogController alInstance = ActivityLogController.GetInstance();
            Console.Clear();

            Console.Write("To go back press any button\n");

            alInstance.DisplayActivityLog();

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            MainMenu.NavBar();


            if (keyInfo.Key == ConsoleKey.Escape)
                MainMenu.ShowMainMenu();
            else
                MainMenu.ShowMainMenu();
        }
    }
}
