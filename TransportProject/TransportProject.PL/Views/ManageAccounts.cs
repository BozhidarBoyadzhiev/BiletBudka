using TransportProject.PL.Controllers;
using TransportProject.DAL.Models;

namespace TransportProject.PL.Views
{
    public class ManageAccounts
    {
        // Display the manage accounts view
        public static void GetManageAccounts()
        {
            AccountController acInstance = AccountController.GetInstance();
            Console.Clear();

            // Get the list of user accounts from the controller
            List<Account> accounts = acInstance.GetAccounts();

            // Display the list of user accounts
            acInstance.BrowseUsers(accounts);
        }
    }
}
