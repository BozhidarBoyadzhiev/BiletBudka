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
        private static BoughtTicketService serviceInstance = BoughtTicketService.GetInstance();

        public static BoughtTicketController GetInstance()
        {
            if (instance == null)
            {
                instance = new BoughtTicketController();
            }

            return instance;
        }

        private BoughtTicketController() { }

        public void GetAllTickets()
        {
            AccountController acInstance = AccountController.GetInstance();
            TicketController tcInstance = TicketController.GetInstance();
            BoughtTicketController btInstance = BoughtTicketController.GetInstance();

            List<Account> accounts = acInstance.GetAccount(LogInMenu.userLogged);

            bool isThereAnyTicket = false;

            foreach (var account in accounts)
            {
                List<BoughtTicket> boughtTickets = btInstance.GetAccountByUserId(account.Id);

                foreach (var boughtTicket in boughtTickets)
                {
                    List<Ticket> tickets = tcInstance.GetTicketById(boughtTicket.TicketId);

                    foreach (var ticket in tickets)
                    {
                        if (ticket.Id == boughtTicket.TicketId)
                        {
                            TicketController.DisplayTicketInfo(ticket);
                            Console.WriteLine();
                            isThereAnyTicket = true;
                        }
                    }
                }
            }

            if (!isThereAnyTicket)
            {
                acInstance.Error("You do not have any reserved tickets.", "profile");
            }
        }


        public List<BoughtTicket> GetAccountByUserId(int id)
        {
            return serviceInstance.GetAllTicketsByUserId(id);
        }
    }
}
