using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class ProfileMenu
    {
        public static void GetProfileMenu(string error = "")
        {
            BoughtTicketController btInstance = BoughtTicketController.GetInstance();

            if (error == "")
            {
                btInstance.BrowseTickets();
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(error);
            Console.ForegroundColor = ConsoleColor.White;

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            Console.Clear();
            MainMenu.NavBar();
            MainMenu.HandleMenuOption(keyInfo.KeyChar);
        }
    }
}
