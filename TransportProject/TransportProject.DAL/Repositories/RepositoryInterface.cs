using System.Data.SqlTypes;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    // Interface defining the contract for a repository managing tickets
    public interface ITicketRepository
    {
        List<Ticket> GetAllTickets();
        List<Ticket> GetTicketById(int id);
        void AddTicket(string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void DeleteTicket(int id);
    }

    // Interface defining the contract for a repository managing bought tickets
    public interface IBoughtTicketRepository
    {
        List<BoughtTicket> GetAllTicketsByUserId(int userId);
        void AddTicket(int userId, int ticketId);
        void DeleteTicket(int userId, int ticketId);
        void DeleteAllTicketsByTicketId(int ticketId);
    }

    // Interface defining the contract for a repository managing activity log
    public interface IActivityLogRepository
    {
        List<ActivityLog> GetActivityLog();
        void AddActivity(int userId, string activity, SqlDateTime timestamp);
    }

    // Interface defining the contract for a repository managing accounts
    public interface IAccountRepository
    {
        List<Account> GetAccounts();
        List<Account> GetAccountByName(string username);
        void AddAccount(string username, string password);
        void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false);
        void DeleteAccount(string username);
        void ReinstateAccount(string username);
    }
}
