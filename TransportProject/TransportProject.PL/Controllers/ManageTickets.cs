using System.Data.SqlTypes;
using TransportProject.DAL.Models;
using TransportProject.PL.Views;

namespace TransportProject.PL.Controllers
{
    public class ManageTicketsController : IManageTicketsController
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

        // Show the manage tickets menu
        public void ShowManageTickets()
        {
            ManageTicketsMenu.GetManageTickets();
        }

        // Browse through and manage tickets
        public void BrowseTickets(List<Ticket> tickets, string message = "To update ticket's information press \"Enter\"\nTo add ticket press \"A\"\nTo delete ticket press \"Backspace\" \nPress \"Escape\" to go back")
        {
            scroll = 0;
            selectedIndex = 0;
            AccountController acInstance = AccountController.GetInstance();

            ConsoleKey key;
            do
            {
                Console.Clear(); // Clear only the ticket section, not the entire console
                DisplayTickets(selectedIndex, tickets, message);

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
                    case ConsoleKey.A:
                        AddTicket(tickets);
                        break;
                    case ConsoleKey.Backspace:
                        Console.Clear();

                        if (tickets[selectedIndex].Passed)
                        {
                            BrowseTickets(tickets, "You cannot delete a ticket when it's already deleted");
                        }

                        Console.Write("Are you sure you want to delete this ticket? \nIf you want to delete the ticket press 'y' \nIf you want to cancel the deletion press any button\n");

                        ConsoleKey confirmKey = Console.ReadKey(true).Key;

                        if (confirmKey == ConsoleKey.Y)
                        {
                            aLogInstance.CreateActivity(LogInMenu.userId, "Admin has deleted a ticket with id: " + tickets[selectedIndex].Id);
                            serviceController.DeleteTicket(tickets[selectedIndex].Id);
                            btController.DeleteAllTicketsByTicketId(tickets[selectedIndex].Id);
                        }
                        else
                        {
                            BrowseTickets(tickets, "Deletion canceled.");
                        }

                        ShowManageTickets();
                        scroll = 0;
                        break;
                    case ConsoleKey.Enter:
                        UpdateTicketInfo(tickets);
                        break;

                    case ConsoleKey.Escape:
                        acInstance.ShowMainMenu();
                        break;
                }
            } while (key != ConsoleKey.Escape);
        }

        // Display ticket information
        private void DisplayTickets(int selectedIdx, List<Ticket> tickets, string message = "To update ticket's information press \"Enter\"\nTo add ticket press \"A\"\nTo delete ticket press \"Backspace\" \nPress \"Escape\" to go back")
        {
            Console.WriteLine(message);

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
                Console.ForegroundColor = ConsoleColor.White;
            }

            if (scroll < 0)
                scroll = 0;
            else if (scroll > visibleTicketCount * 7)
                scroll = visibleTicketCount * 7;

            Console.SetCursorPosition(0, scroll);
        }

        // Update ticket information
        private void UpdateTicketInfo(List<Ticket> tickets)
        {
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

            if (accountController.IsEmpty(vehicle, depPlace) && accountController.IsEmpty(arrivPlace, price))
                BrowseTickets(tickets, "All inputs are required");

            string confirm = accountController.GetUserInput("Enter your password to confirm or type \"cancel\": ", isPassword: true);

            if (confirm == null)
                return; // If Escaped, return to the main menu

            if (confirm != "cancel" && accountController.VerifyPassword(LogInMenu.userName, confirm))
            {
                tickets[selectedIndex].TypeOfVehicle = vehicle;
                tickets[selectedIndex].DeparturePlace = depPlace;
                tickets[selectedIndex].ArrivalPlace = arrivPlace;
                tickets[selectedIndex].TicketPrice = Convert.ToDouble(price);

                aLogInstance.CreateActivity(LogInMenu.userId, "Admin has updated a ticket with id: " + tickets[selectedIndex].Id);
                serviceController.UpdateTicket(tickets[selectedIndex].Id, vehicle, depPlace, arrivPlace, Convert.ToDouble(price), tickets[selectedIndex].DepartureDate, tickets[selectedIndex].ArrivalDate);
                BrowseTickets(tickets);
            }
            else
            {
                BrowseTickets(tickets, "Wrong password or you canceled the update process.");
            }
        }

        // Add ticket information
        private void AddTicket(List<Ticket> tickets)
        {
            Console.Clear();
            string typeofvehicle = accountController.GetUserInput("Please enter the new type of transport: ");

            if (typeofvehicle == null)
                return; // If Escaped, return to the main menu

            string depPlace = accountController.GetUserInput("Please enter the new departure place: ");

            if (depPlace == null)
                return; // If Escaped, return to the main menu

            string arrivPlace = accountController.GetUserInput("Please enter the new arrival place: ");

            if (arrivPlace == null)
                return; // If Escaped, return to the main menu

            double price = Convert.ToDouble(accountController.GetUserInput("Please enter the new price: "));

            if (price == null)
                return; // If Escaped, return to the main menu

            SqlDateTime depTime = SqlDateTime.MinValue; // Assign default value
            SqlDateTime arrivTime = SqlDateTime.MinValue; // Assign default value

            string depTimeString = accountController.GetUserInput("Please enter the new departure time (yyyy-MM-dd HH:mm:ss): ");
            if (DateTime.TryParse(depTimeString, out DateTime depTimeValue))
            {
                depTime = new SqlDateTime(depTimeValue);
            }
            else
            {
                BrowseTickets(tickets, "Wrong format. Please follow how to type it, from the given example!");
            }

            string arrivTimeString = accountController.GetUserInput("Please enter the new arrival time (yyyy-MM-dd HH:mm:ss): ");
            if (DateTime.TryParse(arrivTimeString, out DateTime arrivTimeValue))
            {
                arrivTime = new SqlDateTime(arrivTimeValue);
            }
            else
            {
                BrowseTickets(tickets, "Wrong format. Please follow how to type it, from the given example!");
            }

            if (accountController.IsEmpty(typeofvehicle, depPlace) && accountController.IsEmpty(arrivPlace, price.ToString()) && accountController.IsEmpty(depTimeString, arrivTimeString))
                BrowseTickets(tickets, "All inputs are required");

            string confirm = accountController.GetUserInput("Enter your password to confirm or type \"cancel\": ", isPassword: true);

            if (confirm == null)
                return; // If Escaped, return to the main menu

            if (confirm != "cancel" && accountController.VerifyPassword(LogInMenu.userName, confirm))
            {
                aLogInstance.CreateActivity(LogInMenu.userId, "Admin has added a ticket");
                serviceController.CreateTicket(typeofvehicle, depPlace, arrivPlace, price, depTime, arrivTime);
                BrowseTickets(tickets);
            }
            else
            {
                BrowseTickets(tickets, "Wrong password or you canceled the adding process.");
            }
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
