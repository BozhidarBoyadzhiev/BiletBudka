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

        public static bool VerifyPassword(string inputPassword, string hashedPassword)
        {
            string inputPasswordHash = repositoryInstance.ConvertToMD5(inputPassword);

            return string.Equals(inputPasswordHash, hashedPassword, StringComparison.OrdinalIgnoreCase);
        }
        static void Main(string[] args)
        {

        }
    }
}
