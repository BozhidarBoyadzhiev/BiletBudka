using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.BLL.Services;
using TransportProject.PL.Views;

namespace TransportProject.PL.Controllers
{
    public class AccountController
    {
        private static AccountController instance = null;
        private static AccountService serviceInstance = AccountService.GetInstance();

        public static AccountController GetInstance()
        {
            if (instance == null)
            {
                instance = new AccountController();
            }

            return instance;
        }

        private AccountController() { }


        public void ShowLoginMenu()
        {
            LoginMenu.GetLoginMenu();
        }

        public void Login(string username, string password)
        {
            if (AccountService.VerifyPassword(username, password))
            {
                Console.WriteLine("Correct password");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Wrong password");
            }

        }
    }
}
