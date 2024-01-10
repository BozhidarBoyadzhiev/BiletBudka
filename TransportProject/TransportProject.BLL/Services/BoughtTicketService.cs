using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class BoughtTicketService
    {
        private static BoughtTicketService instance = null;
        private static BoughtTicketRepository repositoryInstance = BoughtTicketRepository.GetInstance();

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

        public List<BoughtTicket> GetAllTicketsByUserId(int id)
        {
            return repositoryInstance.GetAllTicketsByUserId(id);
        }

        public void CreateReservedTicket(int userid, int ticketid)
        {
            repositoryInstance.AddTicket(userid, ticketid);
        }

        public void DeleteReservedTicket(int userid, int ticketid)
        {
            repositoryInstance.DeleteTicket(userid, ticketid);
        }

        public void DeleteAllTicketsByTicketId(int ticketid)
        {
            repositoryInstance.DeleteAllTicketsByTicketId(ticketid);
        }
    }
}
