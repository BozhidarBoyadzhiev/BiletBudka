using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class BoughtTicketService : IBoughtTicketService
    {
        private static BoughtTicketService instance = null;
        private static BoughtTicketRepository repositoryInstance = BoughtTicketRepository.GetInstance();

        // Singleton pattern to ensure only one instance of BoughtTicketService
        public static BoughtTicketService GetInstance()
        {
            if (instance == null)
            {
                instance = new BoughtTicketService();
            }

            return instance;
        }

        private BoughtTicketService()
        {
        }

        // Retrieve all tickets by user ID
        public List<BoughtTicket> GetAllTicketsByUserId(int userId)
        {
            return repositoryInstance.GetAllTicketsByUserId(userId);
        }

        // Create a reserved ticket
        public void CreateReservedTicket(int userId, int ticketId)
        {
            repositoryInstance.AddTicket(userId, ticketId);
        }

        // Delete a reserved ticket
        public void DeleteReservedTicket(int userId, int ticketId)
        {
            repositoryInstance.DeleteTicket(userId, ticketId);
        }

        // Delete all tickets by ticket ID
        public void DeleteAllTicketsByTicketId(int ticketId)
        {
            repositoryInstance.DeleteAllTicketsByTicketId(ticketId);
        }
    }
}
