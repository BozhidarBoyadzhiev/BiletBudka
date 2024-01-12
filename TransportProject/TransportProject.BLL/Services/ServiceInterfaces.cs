using TransportProject.DAL.Models;
using System.Data.SqlTypes;

namespace TransportProject.BLL.Services
{
    // Interface defining the contract for a repository managing tickets
    public interface ITicketService
    {
        List<Ticket> GetAllTickets();
        List<Ticket> GetTicketById(int id);
        void CreateTicket(string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void UpdateTicket(int id, string typeOfVehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void DeleteTicket(int id);
    }

    // Interface defining the contract for a repository managing bought tickets
    public interface IBoughtTicketService
    {
        List<BoughtTicket> GetAllTicketsByUserId(int userId);
        void CreateReservedTicket(int userId, int ticketId);
        void DeleteReservedTicket(int userId, int ticketId);
        void DeleteAllTicketsByTicketId(int ticketId);
    }

    // Interface defining the contract for a repository managing activity log
    public interface IActivityLogService
    {
        List<ActivityLog> GetActivityLogs();
        void CreateActivity(int userId, string activity, SqlDateTime timestamp);
    }

    // Interface defining the contract for a repository managing accounts
    public interface IAccountService
    {
        List<Account> GetAccounts();
        List<Account> GetAccountByName(string username);
        void CreateAccount(string username, string password);
        void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false);
        void DeleteAccount(string username);
        void ReinstateAccount(string username);
        bool IsEmpty(string? username, string? password);
        bool CheckUnderThreeSymbols(string username, string password);
        bool IsDeleted(string username);
        bool VerifyPassword(string username, string inputPassword);
        bool UniqueUsername(string username);
    }
}
