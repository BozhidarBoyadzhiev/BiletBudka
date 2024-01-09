using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class BrowseMenu
    {
        public static void GetBrowseMenu()
        {
            AccountController accountControllerInstance = AccountController.GetInstance();
            TicketController ticketControllerInstance = TicketController.GetInstance();
            Console.Clear();
            accountControllerInstance.ShowMainMenu("BiletBudka - Browse");
            ticketControllerInstance.GetAllTickets();

            string choice = accountControllerInstance.GetUserInput("What did you choose? ");
        }
    }
}
