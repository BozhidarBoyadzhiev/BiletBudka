using TransportProject.DAL.Models;
using System.Data.SqlTypes;

namespace TransportProject.PL.Controllers
{
    // Interface defining the contract for a repository managing tickets
    public interface ITicketController
    {
        List<Ticket> GetTicketById(int id);
        void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void CreateTicket(string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void DeleteTicket(int id);
        void BrowseTickets(List<Ticket> tickets);
        void DisplayAllTickets();
        List<Ticket> GetAllTickets();
        void ShowProfileMenu();
        void ShowBrowseMenu();
    }

    // Interface defining the contract for a repository managing manager of tickets
    public interface IManageTicketsController
    {
        void ShowManageTickets();
        void BrowseTickets(List<Ticket> tickets, string message);
        void DisplayTicketInfo(Ticket ticket);
    }

    // Interface defining the contract for a repository managing bought tickets
    interface IBoughtTicketController
    {
        List<Ticket> GetAllTickets();
        void BrowseTickets();

        void DeleteAllTicketsByTicketId(int ticketId);

        void CreateReservedTicket(int userId, int ticketId);

        void DeleteReservedTicket(int userId, int ticketId);

        List<BoughtTicket> GetTicketsByUserId(int userId);
    }

    // Interface defining the contract for a repository managing activity log
    interface IActivityLogController
    {
        void ShowActivityLogs();
        List<ActivityLog> GetActivityLogs();
        void CreateActivity(int userId, string activity);
        void DisplayActivityInfo(ActivityLog activityLog, string username);
        void DisplayActivityLog();
    }

    // Interface defining the contract for a repository managing accounts
    interface IAccountController
    {
        void ShowLoginMenu();
        void ShowSignUpMenu();
        void ShowMainMenu(string title = "BiletBudka");
        void ShowManageAccounts();
        string GetUserInput(string prompt, bool isPassword = false);
        bool UniqueUsername(string username);
        bool VerifyPassword(string username, string password);
        bool IsDeleted(string username);
        bool IsEmpty(string username, string password);
        bool CheckUnderThreeSymbols(string username, string password);
        List<Account> GetAccountByName(string username);
        List<Account> GetAccounts();
        void SignUp(string username, string password);
        void DeleteAccount(string username);
        void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false);
        void Error(string errorType, string whereFrom);
        void BrowseUsers(List<Account> account, string message = "To update user's information press \"Enter\"\nTo delete user press \"Backspace\" \nPress \"Escape\" to go back");
        void DisplayUser(Account account);
    }
}
