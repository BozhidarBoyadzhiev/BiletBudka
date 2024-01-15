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

            // Store all not passed tickets into a list
            List<Ticket> notPassedTickets = new List<Ticket>();

            foreach (Ticket ticket in tickets)
            {
                if (!ticket.Passed)
                {
                    if (DateTime.Today > (DateTime)ticket.DepartureDate)
                    {
                        // Delete the ticket which is not validate to the current date
                        tcInstance.DeleteTicket(ticket.Id);
                    }
                    else
                    {
                        // Add the ticket to the notPassedTickets list
                        notPassedTickets.Add(ticket);
                    }
                }
            }

            // Call the BrowseTickets method to display the tickets
            tcInstance.BrowseTickets(notPassedTickets);
        }
    }
}