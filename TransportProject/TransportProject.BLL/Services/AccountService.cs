using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class AccountService
    {
        private static AccountService instance = null;
        private static AccountRepository repositoryInstance = AccountRepository.GetInstance();

        public static AccountService GetInstance()
        {
            if (instance == null)
            {
                instance = new AccountService();
            }

            return instance;
        }

        private AccountService()
        {

        }

        public List<Account> GetAccount(string username)
        {
            return repositoryInstance.GetAccountByName(username);
        }

        public void CreateAccount(string username, string password)
        {
            repositoryInstance.AddAccount(username, password);
        }

        public void UpdateAccount(int id, string username, string password, string userlevel, bool deleted)
        {
            repositoryInstance.UpdateAccount(id, username, password, userlevel, deleted);
        }

        public void DeleteAccount(string username)
        {
            repositoryInstance.DeleteAccount(username);
        }

        public static bool VerifyPassword(string username, string inputPassword)
        {
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            string inputPasswordHash = repositoryInstance.ConvertToMD5(inputPassword);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                    return string.Equals(inputPasswordHash, account.Password, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        public static bool UniqueUsername(string username)
        {
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                    return true;
            }

            return false;
        }

        static void Main(string[] args)
        {

        }
    }
}
