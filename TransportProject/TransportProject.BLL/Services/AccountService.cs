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

        public List<Account> GetAccounts()
        {
            return repositoryInstance.GetAccounts();
        }

        public List<Account> GetAccountByName(string username)
        {
            return repositoryInstance.GetAccountByName(username);
        }

        public void CreateAccount(string username, string password)
        {
            repositoryInstance.AddAccount(username, password);
        }

        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            repositoryInstance.UpdateAccount(id, username, password, userlevel, deleted);
        }

        public void DeleteAccount(string username)
        {
            repositoryInstance.DeleteAccount(username);
        }
        public void ReinstateAccount(string username)
        {
            repositoryInstance.ReinstateAccount(username);
        }

        public static bool IsEmpty(string? username, string? password)
        {
            return string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password);
        }

        public static bool CheckUnderThreeSymbols(string username, string password)
        {
            return username.Length > 3 && password.Length > 3;
        }


        public static bool IsDeleted(string username)
        {
            bool isDeleted = false;
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                {
                    isDeleted = account.Deleted == true;
                    break;
                }
            }

            return isDeleted;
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
