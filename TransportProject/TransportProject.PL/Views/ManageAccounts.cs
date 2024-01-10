using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class ManageAccounts
    {
        public static void GetManageAccounts()
        {
            AccountController acInstance = AccountController.GetInstance();
            Console.Clear();

            List<Account> accounts = acInstance.GetAccounts();

            acInstance.BrowseUsers(accounts);
        }
    }
}
