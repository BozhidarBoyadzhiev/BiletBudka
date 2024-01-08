using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.PL.Controllers;

namespace TransportProject.PL.Run
{
    public class Source
    {
        static void Main(string[] args)
        {
            AccountController controllerInstance = AccountController.GetInstance();


            //controllerInstance.ShowSignUpMenu();
            //controllerInstance.ShowLoginMenu();
            controllerInstance.ShowMainMenu("BiletBudka");
        }
    }
}