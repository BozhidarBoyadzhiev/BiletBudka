using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class BrowseMenu
    {
        // Method to display the browse menu
        public static void GetBrowseMenu()
        {
            // Get an instance of the TicketController
            TicketController tcInstance = TicketController.GetInstance();

            // Clear the console
            Console.Clear();

            // Get all tickets from the TicketController
            List<Ticket> tickets = tcInstance.GetAllTickets();

            // Call the BrowseTickets method to display the tickets
            tcInstance.BrowseTickets(tickets);
        }
    }
}