using Microsoft.Data.SqlClient;
using StorageManagementSystem.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public class AccountRepository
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

        public string ConvertToMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes);
            }
        }

        public Account MapToAccount(SqlDataReader reader)
        {
            Account account = new Account();

            account.Id = reader.GetInt32(0);
            account.UserName = reader.GetString(1);
            account.Password = reader.GetString(2);
            account.UserLevel = reader.GetString(3);
            account.Deleted = reader.GetBoolean(4);

            return account;
        }

        public List<Account> GetAccounts()
        {
            List<Account> account = new List<Account>();

            string commandString = $"SELECT * FROM Users";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        account.Add(MapToAccount(reader));
                    }
                }
            }

            return account;
        }
        public List<Account> GetAccountByName(string username)
        {
            List<Account> account = new List<Account>();

            string commandString = $"SELECT * FROM Users WHERE [UserName]='{username}'";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        account.Add(MapToAccount(reader));
                    }
                }
            }

            return account;
        }

        public void AddAccount(string username, string password)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = $"INSERT INTO Users ([UserName],[Password]) VALUES(@UserName,@Password)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);


            string hashedPassword = ConvertToMD5(password);

            command.Parameters.AddWithValue("@UserName", username);
            command.Parameters.AddWithValue("@Password", hashedPassword);

            command.ExecuteNonQuery();
        }

        public void UpdateAccount(int id, string username, string password, string userlevel = "user", bool deleted = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [Users] SET " +
                "[UserName] = @UserName, " +
                "[Password] = @Password, " +
                "[UserLevel] = @UserLevel, " +
                "[Deleted] = @Deleted " +
                "WHERE [UserId] = @UserId";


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

        public void DeleteAccount(string username)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [Users] SET " +
                "[Deleted] = @Deleted " +
                "WHERE [UserName] = @Username";


            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Deleted", 1);
            command.Parameters.AddWithValue("@UserName", username);

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void ReinstateAccount(string username)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [Users] SET " +
                "[Deleted] = @Deleted " +
                "WHERE [UserName] = @Username";


            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Deleted", 0);
            command.Parameters.AddWithValue("@UserName", username);

            command.ExecuteNonQuery();

            connection.Close();
        }

        static void Main(string[] args)
        {

        }
    }
}