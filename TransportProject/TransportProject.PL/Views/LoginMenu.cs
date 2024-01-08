using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class LogInMenu
    {
        public static void GetLogInMenu()
        {


            AccountController controllerInstance = AccountController.GetInstance();

            Console.Clear();
            controllerInstance.ShowMenu();

            string username;
            string password;

            Console.WriteLine("LogIn Form:");
            Console.Write("Please enter your username: ");
            username = Console.ReadLine();

            Console.Write("Please enter your password: ");
            password = Console.ReadLine();

            controllerInstance.Login(username, password);
        }
    }
}
