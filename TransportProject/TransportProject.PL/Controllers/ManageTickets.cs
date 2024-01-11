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
    public class ManageTicketsController
    {
        private static ManageTicketsController instance = null;
        private static TicketController serviceController = TicketController.GetInstance();
        private static AccountController accountController = AccountController.GetInstance();
        private static BoughtTicketController btController = BoughtTicketController.GetInstance();
        private static ActivityLogController aLogInstance = ActivityLogController.GetInstance();
        private int selectedIndex = 0;
        private int scroll = 0;

        public static ManageTicketsController GetInstance()
        {
            if (instance == null)
            {
                instance = new ManageTicketsController();
            }

            return instance;
        }

        private ManageTicketsController() { }

        public void ShowManageTickets()
        {
            ManageTicketsMenu.GetManageTickets();
        }

        public void BrowseTickets(List<Ticket> ticket, string message = "To update ticket's information press \"Enter\"\nTo delete user press \"Backspace\" \nPress \"Escape\" to go back")
        {
            AccountController acInstance = AccountController.GetInstance();

            ConsoleKey key;
            do
            {
                Console.Clear(); // Clear only the ticket section, not the entire console
                DisplayTickets(selectedIndex, ticket, message);

                key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = Math.Max(0, selectedIndex - 1);
                        scroll -= 8;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = Math.Min(ticket.Count - 1, selectedIndex + 1);

                        scroll += 8;
                        break;
                    case ConsoleKey.Backspace:
                        Console.Clear();

                        if (ticket[selectedIndex].Passed == true)
                        {
                            BrowseTickets(ticket, "You cannot delete a ticket when it's already deleted");
                        }

                        Console.Write("Are you sure you want to delete your account? \nIf you want to delete your account press 'y' \nIf you want to cancel the deletion press any button\n");

                        ConsoleKey confirmKey = Console.ReadKey(true).Key;

                        if (confirmKey == ConsoleKey.Y)
                        {
                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has deleted a ticket with id: " + ticket[selectedIndex].Id);
                            serviceController.DeleteTicket(ticket[selectedIndex].Id);
                            btController.DeleteAllTicketsByTicketId(ticket[selectedIndex].Id);
                        }
                        else
                        {
                            BrowseTickets(ticket, "Deletion canceled.");
                        }

                        ShowManageTickets();
                        scroll = 0;
                        break;
                    case ConsoleKey.Enter:
                        Console.Clear();
                        string vehicle = accountController.GetUserInput("Please enter the new type of transport: ");

                        if (vehicle == null)
                            return; // If Escaped, return to the main menu

                        string depPlace = accountController.GetUserInput("Please enter the new departure place: ");

                        if (depPlace == null)
                            return; // If Escaped, return to the main menu

                        string arrivPlace = accountController.GetUserInput("Please enter the new arrival place: ");

                        if (arrivPlace == null)
                            return; // If Escaped, return to the main menu

                        string price = accountController.GetUserInput("Please enter the new price: ");

                        if (price == null)
                            return; // If Escaped, return to the main menu

                        if (accountController.IsEmpty(vehicle, depPlace) == true && accountController.IsEmpty(arrivPlace, price))
                            BrowseTickets(ticket, "All inputs are required");

                        string confirm = accountController.GetUserInput("Enter your password to confirm or type \"cancel\": ", isPassword: true);

                        if (confirm == null)
                            return; // If Escaped, return to the main menu

                        if (confirm != "cancel" && accountController.VerifyPassword(LogInMenu.userName, confirm))
                        {
                            ticket[selectedIndex].TypeOfVehicle = vehicle;
                            ticket[selectedIndex].DeparturePlace = depPlace;
                            ticket[selectedIndex].ArrivalPlace = arrivPlace;
                            ticket[selectedIndex].TicketPrice = Convert.ToDouble(price);

                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has updated an ticket with id: " + ticket[selectedIndex].Id);
                            serviceController.UpdateTicket(ticket[selectedIndex].Id, vehicle, depPlace, arrivPlace, Convert.ToDouble(price), ticket[selectedIndex].DepartureDate, ticket[selectedIndex].ArrivalDate);
                            BrowseTickets(ticket);
                        }
                        else
                            BrowseTickets(ticket, "Wrong password or you canceled the update process.");

                        break;

                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        private void DisplayTickets(int selectedIdx, List<Ticket> ticket, string message = "To update ticket's information press \"Enter\"\nTo delete user press \"Backspace\" \nPress \"Escape\" to go back")
        {
            Console.WriteLine(message);

            int visibleTicketCount = Math.Min(Console.WindowHeight - 5, ticket.Count);
            int halfVisibleCount = visibleTicketCount / 2;

            int startIdx = Math.Max(0, selectedIdx - halfVisibleCount);
            int endIdx = Math.Min(startIdx + visibleTicketCount, ticket.Count);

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

                DisplayTicketInfo(ticket[i]);
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.SetCursorPosition(0, scroll);
        }

        public void DisplayTicketInfo(Ticket ticket)
        {

            Console.WriteLine("╔═════════════════════════════════════════════╗");
            Console.WriteLine($"║ Id: {ticket.Id,-16}                        ║");
            Console.WriteLine($"║ Type of Vehicle: {ticket.TypeOfVehicle,-26} ║");
            Console.WriteLine($"║ Departure Place: {ticket.DeparturePlace,-26} ║");
            Console.WriteLine($"║ Arrival Place:   {ticket.ArrivalPlace,-26} ║");
            Console.WriteLine($"║ Ticket Price:    {ticket.TicketPrice,-26:C} ║");
            Console.WriteLine($"║ Departure Date:  {ticket.DepartureDate,-26} ║");
            Console.WriteLine($"║ Arrival Date:    {ticket.ArrivalDate,-26} ║");
            Console.WriteLine($"║ Is the ticket deleted:    {(ticket.Passed ? "Yes" : "No"),-17} ║");
            Console.WriteLine("╚═════════════════════════════════════════════╝");
        }
    }
}
