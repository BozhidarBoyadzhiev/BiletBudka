using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.BLL.Services;

namespace TransportProject.PL
{
    public class Program
    {
        static void Main(string[] args)
        {
            AccountService instance = AccountService.GetInstance();

            instance.CreateAccount("Ivan", "123");

            Console.WriteLine("hi");
        }
    }
}
