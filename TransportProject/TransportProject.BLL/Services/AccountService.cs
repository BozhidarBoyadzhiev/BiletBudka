using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class AccountService
    {
        private static AccountService instance = null;
        private static AccountRepository repositoryInstance = AccountRepository.GetInstance();

        // Singleton pattern to ensure only one instance of AccountService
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

        // Retrieve all accounts
        public List<Account> GetAccounts()
        {
            return repositoryInstance.GetAccounts();
        }

        // Retrieve accounts by username
        public List<Account> GetAccountByName(string username)
        {
            return repositoryInstance.GetAccountByName(username);
        }

        // Create a new account
        public void CreateAccount(string username, string password)
        {
            repositoryInstance.AddAccount(username, password);
        }

        // Update an existing account
        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            repositoryInstance.UpdateAccount(id, username, password, userlevel, deleted);
        }

        // Delete an account
        public void DeleteAccount(string username)
        {
            repositoryInstance.DeleteAccount(username);
        }

        // Reinstate a deleted account
        public void ReinstateAccount(string username)
        {
            repositoryInstance.ReinstateAccount(username);
        }

        // Check if username or password is empty or contains only whitespaces
        public static bool IsEmpty(string? username, string? password)
        {
            return string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password);
        }

        // Check if username and password have at least three symbols
        public static bool CheckUnderThreeSymbols(string username, string password)
        {
            return username.Length > 3 && password.Length > 3;
        }

        // Check if an account with the given username is deleted
        public static bool IsDeleted(string username)
        {
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                {
                    return account.Deleted;
                }
            }

            return false;
        }

        // Verify the password for a given username
        public static bool VerifyPassword(string username, string inputPassword)
        {
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            string inputPasswordHash = repositoryInstance.ConvertToMD5(inputPassword);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                {
                    return string.Equals(inputPasswordHash, account.Password, StringComparison.OrdinalIgnoreCase);
                }
            }

            return false;
        }

        // Check if the given username is unique
        public static bool UniqueUsername(string username)
        {
            List<Account> accounts = repositoryInstance.GetAccountByName(username);

            foreach (Account account in accounts)
            {
                if (account.UserName == username)
                {
                    return true;
                }
            }

            return false;
        }

        static void Main(string[] args)
        {
        }
    }
}
