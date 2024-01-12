using System.Data.SqlTypes;
using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class TicketService : ITicketService
    {
        private static TicketService instance = null;
        private static TicketRepository repositoryInstance = TicketRepository.GetInstance();

        // Singleton pattern to ensure only one instance of TicketService
        public static TicketService GetInstance()
        {
            if (instance == null)
            {
                instance = new TicketService();
            }

            return instance;
        }

        private TicketService()
        {
        }

        // Retrieve all tickets
        public List<Ticket> GetAllTickets()
        {
            return repositoryInstance.GetAllTickets();
        }

        // Retrieve ticket by ID
        public List<Ticket> GetTicketById(int id)
        {
            return repositoryInstance.GetTicketById(id);
        }

        // Create a new ticket
        public void CreateTicket(string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            repositoryInstance.AddTicket(typeOfVehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        // Update an existing ticket
        public void UpdateTicket(int id, string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            repositoryInstance.UpdateTicket(id, typeOfVehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        // Delete a ticket by ID
        public void DeleteTicket(int id)
        {
            repositoryInstance.DeleteTicket(id);
        }
    }
}