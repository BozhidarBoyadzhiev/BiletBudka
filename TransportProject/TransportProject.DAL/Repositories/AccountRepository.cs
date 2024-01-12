using Microsoft.Data.SqlClient;
using TransportProject.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public interface IAccountRepository
    {
        List<Account> GetAccounts();
        List<Account> GetAccountByName(string username);
        void AddAccount(string username, string password);
        void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false);
        void DeleteAccount(string username);
        void ReinstateAccount(string username);
    }

    public class AccountRepository : IAccountRepository
    {
        private static AccountRepository instance = null;

        public static AccountRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new AccountRepository();
            }

            return instance;
        }

        private AccountRepository() { }

        // Convert input string to MD5 hash
        public string ConvertToMD5(string input)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes);
            }
        }

        // Map SqlDataReader to Account object
        public Account MapToAccount(SqlDataReader reader)
        {
            Account account = new Account
            {
                Id = reader.GetInt32(0),
                UserName = reader.GetString(1),
                Password = reader.GetString(2),
                UserLevel = reader.GetString(3),
                Deleted = reader.GetBoolean(4)
            };

            return account;
        }

        // Retrieve all accounts
        public List<Account> GetAccounts()
        {
            List<Account> accounts = new List<Account>();

            string commandString = $"SELECT * FROM Users";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accounts.Add(MapToAccount(reader));
                    }
                }
            }

            return accounts;
        }

        // Retrieve accounts by username
        public List<Account> GetAccountByName(string username)
        {
            List<Account> accounts = new List<Account>();

            string commandString = $"SELECT * FROM Users WHERE [UserName]=@Username";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            accounts.Add(MapToAccount(reader));
                        }
                    }
                }
            }

            return accounts;
        }

        // Add a new account
        public void AddAccount(string username, string password)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = "INSERT INTO Users (UserName, Password) VALUES (@UserName, @Password)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            string hashedPassword = ConvertToMD5(password);

            command.Parameters.AddWithValue("@UserName", username);
            command.Parameters.AddWithValue("@Password", hashedPassword);

            command.ExecuteNonQuery();
        }

        // Update an existing account
        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE Users SET " +
                "UserName = @UserName, " +
                "Password = @Password, " +
                "UserLevel = @UserLevel, " +
                "Deleted = @Deleted " +
                "WHERE UserId = @UserId";

            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            string hashedPassword = ConvertToMD5(password);

            command.Parameters.AddWithValue("@UserName", username);
            command.Parameters.AddWithValue("@Password", hashedPassword);
            command.Parameters.AddWithValue("@UserLevel", userlevel);
            command.Parameters.AddWithValue("@Deleted", deleted);
            command.Parameters.AddWithValue("@UserId", id);

            command.ExecuteNonQuery();

            connection.Close();
        }

        // Soft delete an account
        public void DeleteAccount(string username)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE Users SET " +
                "Deleted = 1 " +
                "WHERE UserName = @Username";

            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Username", username);

            command.ExecuteNonQuery();

            connection.Close();
        }

        // Reinstate a deleted account
        public void ReinstateAccount(string username)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE Users SET " +
                "Deleted = 0 " +
                "WHERE UserName = @Username";

            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Username", username);

            command.ExecuteNonQuery();

            connection.Close();
        }

        static void Main(string[] args)
        {
        }
    }
}
