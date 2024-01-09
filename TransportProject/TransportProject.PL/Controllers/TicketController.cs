using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.BLL.Services;
using TransportProject.PL.Views;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Controllers
{
    public class TicketController
    {
        private static TicketController instance = null;
        private static TicketService serviceInstance = TicketService.GetInstance();
        private List<Ticket> tickets;
        private int selectedIndex;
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

        public List<Ticket> GetTicketById(int id)
        {
            return serviceInstance.GetTicketById(id);
        }

        public void BrowseTickets()
        {
            tickets = serviceInstance.GetAllTickets();
            selectedIndex = 0;

            ConsoleKey key;
            do
            {
                Console.Clear(); // Clear only the ticket section, not the entire console
                DisplayTickets(selectedIndex); // Pass the selectedIndex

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
                            Ticket selectedTicket = tickets[selectedIndex];
                            // Pass the ID to a function
                            ProcessSelectedTicket(selectedTicket.Id);
                        }
                        break;
                    case ConsoleKey.Escape:
                        AccountController acInstance = AccountController.GetInstance();
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        private void DisplayTickets(int selectedIdx)
        {
            if (LogInMenu.userSession) Console.WriteLine("If you want to buy a ticket press \"Enter\" and make sure the green outline is at the right ticket.\nPress \"Escape\" to go back");
            else
                Console.WriteLine("If you want to purchase a ticket you have to login in first. If you do not have an account make a one! \nPress \"Escape\" to go back");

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

                DisplayTicketInfo(tickets[i]);
            }
            
            if (scroll <= 0)
                scroll = 0;

            if (scroll == 40)
                scroll -= 4;

            if (scroll >= 72)
                scroll = 56;

            Console.SetCursorPosition(0, scroll);
        }



        private void ProcessSelectedTicket(int ticketId)
        {
            // Handle the selected ticket's ID here
            Console.WriteLine($"Selected Ticket ID: {ticketId}");
        }

        public static void DisplayTicketInfo(Ticket ticket)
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

        public void GetAllTickets()
        {
            List<Ticket> tickets = serviceInstance.GetAllTickets();

            foreach (Ticket ticket in tickets)
            {
                DisplayTicketInfo(ticket);
            }
        }

        public void ShowProfileMenu()
        {
            ProfileMenu.GetProfileMenu();
        }

        public void ShowBrowseMenu()
        {
            BrowseMenu.GetBrowseMenu();
        }
    }
}
