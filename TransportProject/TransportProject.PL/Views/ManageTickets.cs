using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class ManageTicketsMenu
    {
        // Display the manage tickets menu
        public static void GetManageTickets()
        {
            // Get instances of TicketController and ManageTicketsController
            TicketController tcInstance = TicketController.GetInstance();
            ManageTicketsController mtInstance = ManageTicketsController.GetInstance();

            Console.Clear();

            // Get the list of all tickets from the TicketController
            List<Ticket> tickets = tcInstance.GetAllTickets();

            // Browse and manage the tickets using ManageTicketsController
            mtInstance.BrowseTickets(tickets);
        }
    }
}