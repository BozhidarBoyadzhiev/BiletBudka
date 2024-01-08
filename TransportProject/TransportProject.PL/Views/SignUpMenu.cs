using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class SignUpMenu
    {
        public static void GetSignUpMenu()
        {
            AccountController controllerInstance = AccountController.GetInstance();

            Console.Clear();
            controllerInstance.ShowMenu();

            string username;
            string password;

            Console.WriteLine("SignUp Form:");
            Console.Write("Please enter your username: ");
            username = Console.ReadLine();

            Console.Write("Please enter your password: ");
            password = Console.ReadLine();

            controllerInstance.SignUp(username, password);
        }
    }
}
