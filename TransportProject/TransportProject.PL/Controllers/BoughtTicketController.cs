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
    public class BoughtTicketController
    {
        private static BoughtTicketController instance = null;
        private static TicketController tInstance = TicketController.GetInstance();
        private static BoughtTicketService serviceInstance = BoughtTicketService.GetInstance();
        private static ActivityLogController aLogInstance = ActivityLogController.GetInstance();
        private int selectedIndex;
        private int scroll = 0;

        public static BoughtTicketController GetInstance()
        {
            if (instance == null)
            {
                instance = new BoughtTicketController();
            }

            return instance;
        }

        private BoughtTicketController() { }

        public List<Ticket> GetAllTickets()
        {
            AccountController acInstance = AccountController.GetInstance();
            BoughtTicketController btInstance = BoughtTicketController.GetInstance();
            TicketController tcInstance = TicketController.GetInstance();

            List<Account> accounts = acInstance.GetAccountByName(LogInMenu.userName);
            List<Ticket> allTickets = new List<Ticket>();

            bool isThereAnyTicket = false;

 
            List<BoughtTicket> boughtTickets = btInstance.GetTicketsByUserId(LogInMenu.userId);

            foreach (var boughtTicket in boughtTickets)
            {
                if (boughtTicket.Passed == false)
                {
                    List<Ticket> ticketsForId = tcInstance.GetTicketById(boughtTicket.TicketId);

                    allTickets.AddRange(ticketsForId); // Add fetched tickets to the list

                    if (ticketsForId.Count > 0)
                    {
                        isThereAnyTicket = true;
                    }
                }
            }

            if (!isThereAnyTicket)
            {
                acInstance.Error("You do not have any reserved tickets.", "profile");
            }

            return allTickets;
        }



        private void DisplayTickets(int selectedIdx, List<Ticket> tickets)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("If you want to discard a ticket press \"Enter\" and make sure the red outline is at the right ticket.\nPress \"Escape\" to go back");

            int visibleTicketCount = Math.Min(Console.WindowHeight - 5, tickets.Count);
            int halfVisibleCount = visibleTicketCount / 2;

            int startIdx = Math.Max(0, selectedIdx - halfVisibleCount);
            int endIdx = Math.Min(startIdx + visibleTicketCount, tickets.Count);

            for (int i = startIdx; i < endIdx; i++)
            {
                if (i == selectedIdx)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                tInstance.DisplayTicketInfo(tickets[i]);
            }

            Console.SetCursorPosition(0, scroll);
        }

        public void BrowseTickets()
        {
            AccountController acInstance = AccountController.GetInstance();
            List<Ticket> tickets = GetAllTickets();

            selectedIndex = 0;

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
                        aLogInstance.CreateActivity(LogInMenu.userId, "User has deleted a ticket with id: " + tickets[selectedIndex].Id + " from his account: ");
                        DeleteReservedTicket(LogInMenu.userId, tickets[selectedIndex].Id);
                        acInstance.ShowMainMenu();
                        break;
                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        public void DeleteAllTicketsByTicketId(int ticketid)
        {
            serviceInstance.DeleteAllTicketsByTicketId(ticketid);
        }

        public void CreateReservedTicket(int userid, int ticketid)
        {
            serviceInstance.CreateReservedTicket(userid, ticketid);
        }
        public void DeleteReservedTicket(int userid, int ticketid)
        {
            serviceInstance.DeleteReservedTicket(userid, ticketid);
        }

        public List<BoughtTicket> GetTicketsByUserId(int ticketid)
        {
            return serviceInstance.GetAllTicketsByUserId(ticketid);
        }
    }
}
