using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class BrowseMenu
    {
        public static void GetBrowseMenu()
        {
            AccountController acInstance = AccountController.GetInstance();
            TicketController tcInstance = TicketController.GetInstance();
            Console.Clear();

            List<Ticket> tickets = tcInstance.GetAllTickets();

            tcInstance.BrowseTickets(tickets);

        }
    }
}
