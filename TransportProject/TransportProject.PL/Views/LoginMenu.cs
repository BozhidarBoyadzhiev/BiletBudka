using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class LoginMenu
    {
        public static void GetLoginMenu()
        {
            AccountController controllerInstance = AccountController.GetInstance();

            string username;
            string password;

            Console.WriteLine("Login Form:");
            Console.Write("Please enter your username: ");
            username = Console.ReadLine();

            Console.Write("Please enter your password: ");
            password = Console.ReadLine();

            controllerInstance.Login(username, password);
        }
    }
}
