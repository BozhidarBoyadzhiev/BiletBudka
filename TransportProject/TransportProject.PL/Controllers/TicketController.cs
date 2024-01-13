using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using TransportProject.PL.Views;
using System.Data.SqlTypes;

namespace TransportProject.PL.Controllers
{
    public class TicketController : ITicketController
    {
        private static TicketController instance = null;
        private static ActivityLogController aLogInstance = ActivityLogController.GetInstance();
        private static TicketService serviceInstance = TicketService.GetInstance();
        private int selectedIndex = 0;
        private int scroll = 0;

        public static TicketController GetInstance()
        {
            if (instance == null)
            {
                instance = new TicketController();
            }

            return instance;
        }

        private TicketController() { }

        // Get ticket by ID
        public List<Ticket> GetTicketById(int id)
        {
            return serviceInstance.GetTicketById(id);
        }

        // Update ticket information
        public void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            serviceInstance.UpdateTicket(id, typeofvehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        // Add ticket information
        public void CreateTicket(string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            serviceInstance.CreateTicket(typeOfVehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        // Delete a ticket
        public void DeleteTicket(int id)
        {
            serviceInstance.DeleteTicket(id);
        }

        // Display tickets with optional user interaction
        private void DisplayTickets(int selectedIdx, List<Ticket> tickets)
        {
            string purchaseMessage = LogInMenu.userSession
                ? "If you want to buy a ticket press \"Enter\" and make sure the green outline is at the right ticket.\nPress \"Escape\" to go back"
                : "If you want to purchase a ticket you have to log in first. If you do not have an account, make one! \nPress \"Escape\" to go back";

            Console.WriteLine(purchaseMessage);

            int visibleTicketCount = Math.Min(Console.WindowHeight - 5, tickets.Count);
            int halfVisibleCount = visibleTicketCount / 2;

            int startIdx = Math.Max(0, selectedIdx - halfVisibleCount);
            int endIdx = Math.Min(startIdx + visibleTicketCount, tickets.Count);

            for (int i = startIdx; i < endIdx; i++)
            {
                if (i == selectedIdx)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                if (!tickets[i].Passed)
                    DisplayTicketInfo(tickets[i]);

                Console.ForegroundColor = ConsoleColor.White;
            }

            if (scroll < 0)
                scroll = 0;
            else if (scroll > visibleTicketCount * 7)
                scroll = visibleTicketCount * 7;

            Console.SetCursorPosition(0, scroll);
        }

        // Browse tickets with user interaction
        public void BrowseTickets(List<Ticket> tickets)
        {
            scroll = 0;
            selectedIndex = 0;
            AccountController acInstance = AccountController.GetInstance();

            ConsoleKey key;
            do
            {
                Console.Clear(); // Clear only the ticket section, not the entire console
                DisplayTickets(selectedIndex, tickets); // Pass the selectedIndex

                key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = Math.Max(0, selectedIndex - 1);
                        scroll -= 8;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = Math.Min(tickets.Count - 1, selectedIndex + 1);
                        scroll += 8;
                        break;
                    case ConsoleKey.Enter:
                        if (tickets.Count > 0)
                        {
                            if (LogInMenu.userSession)
                            {
                                BoughtTicketController btController = BoughtTicketController.GetInstance();
                                Ticket selectedTicket = tickets[selectedIndex];

                                List<BoughtTicket> boughtTickets = btController.GetTicketsByUserId(LogInMenu.userId);

                                bool hasTicket = boughtTickets.Exists(bTicket => bTicket.TicketId == selectedTicket.Id);

                                if (hasTicket)
                                {
                                    BrowseTickets(tickets);
                                }
                                else
                                {
                                    aLogInstance.CreateActivity(LogInMenu.userId, "User has added a ticket with id: " + selectedTicket.Id);
                                    btController.CreateReservedTicket(LogInMenu.userId, selectedTicket.Id);
                                    acInstance.ShowMainMenu();
                                }
                            }
                        }
                        break;

                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        public void DisplayTicketInfo(Ticket ticket)
        {
            Console.WriteLine("╔═════════════════════════════════════════════╗");
            Console.WriteLine($"║ Type of Vehicle: {ticket.TypeOfVehicle,-26} ║");
            Console.WriteLine($"║ Departure Place: {ticket.DeparturePlace,-26} ║");
            Console.WriteLine($"║ Arrival Place:   {ticket.ArrivalPlace,-26} ║");
            Console.WriteLine($"║ Ticket Price:    {ticket.TicketPrice,-26:C} ║");
            Console.WriteLine($"║ Departure Date:  {ticket.DepartureDate,-26} ║");
            Console.WriteLine($"║ Arrival Date:    {ticket.ArrivalDate,-26} ║");
            Console.WriteLine("╚═════════════════════════════════════════════╝");
        }

        // Display all tickets
        public void DisplayAllTickets()
        {
            List<Ticket> tickets = serviceInstance.GetAllTickets();

            foreach (Ticket ticket in tickets)
            {
                DisplayTicketInfo(ticket);
            }
        }

        // Get all tickets
        public List<Ticket> GetAllTickets()
        {
            return serviceInstance.GetAllTickets();
        }

        // Show profile menu
        public void ShowProfileMenu()
        {
            ProfileMenu.GetProfileMenu();
        }

        // Show browse menu
        public void ShowBrowseMenu()
        {
            BrowseMenu.GetBrowseMenu();
        }
    }
}
