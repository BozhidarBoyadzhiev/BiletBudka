using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class TicketService
    {
        private static TicketService instance = null;
        private static TicketRepository repositoryInstance = TicketRepository.GetInstance();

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

        public List<Ticket> GetAllTickets()
        {
            return repositoryInstance.GetAllTickets();
        }        
        
        public List<Ticket> GetTicketById(int id)
        {
            return repositoryInstance.GetTicketById(id);
        }

        public void CreateTicket(string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            repositoryInstance.AddTicket(typeofvehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        public void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            repositoryInstance.UpdateTicket(id, typeofvehicle, depPlace, arrivPlace, price, depTime, arrivDate, passed);
        }

        public void DeleteTicket(int id)
        {
            repositoryInstance.DeleteTicket(id);
        }

    }
}
