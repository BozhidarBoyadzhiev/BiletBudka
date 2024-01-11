using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class ManageTicketsMenu
    {
        public static void GetManageTickets()
        {
            TicketController tcInstance = TicketController.GetInstance();
            ManageTicketsController mtIstance = ManageTicketsController.GetInstance();
            Console.Clear();

            List<Ticket> tickets = tcInstance.GetAllTickets();

            mtIstance.BrowseTickets(tickets);
        }
    }
}
