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

        public static TicketController GetInstance()
        {
            if (instance == null)
            {
                instance = new TicketController();
            }

            return instance;
        }



        private TicketController() { }

        public void GetAllTickets()
        {
            List<Ticket> tickets = serviceInstance.GetAllTickets();

            foreach (Ticket ticket in tickets)
            {
                Console.WriteLine($"Ticket ID: {ticket.Id}, " +
                    $"TypeOfVehicle: {ticket.TypeOfVehicle}," +
                    $"DeparturePlace: {ticket.DeparturePlace}," +
                    $"ArrivalPlace: {ticket.ArrivalPlace}," +
                    $"TicketPrice: {ticket.TicketPrice}," +
                    $"DepartureDate: {ticket.DepartureDate}," +
                    $"ArrivalDate: {ticket.ArrivalDate}," +
                    $"Passed: {ticket.Passed}");

                Console.WriteLine();
                Console.WriteLine();
            }
        }

        public void ShowBrowseMenu()
        {
            BrowseMenu.GetBrowseMenu();
        }
    }
}
