using Microsoft.Data.SqlClient;

namespace StorageManagementSystem.SqlConnection.Data
{
    public class DBConnection
    {

        private DBConnection() { }

        private static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=TransportDatabase;Trusted_Connection=True;Integrated Security=true;TrustServerCertificate=true";

        public static Microsoft.Data.SqlClient.SqlConnection GetInstance()
        {
            return new Microsoft.Data.SqlClient.SqlConnection(connectionString);
        }
    }

}