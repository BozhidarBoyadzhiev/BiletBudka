using System.Data.SqlClient;

namespace TransportProject.SqlConnection.Data
{
    public class DBConnection
    {
        private DBConnection() { }

        private static string server = "transport-db-project.database.windows.net";
        private static string database = "transportDB";
        private static string username = "BPBoyadzhiev20";
        private static string password = "Azureparolatami12";

        private static string connectionString = $"Server=tcp:{server},1433;Initial Catalog={database};Persist Security Info=False;User ID={username};Password={password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        /*private static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=transportDB;Integrated Security=True;MultipleActiveResultSets=True";*/

        public static Microsoft.Data.SqlClient.SqlConnection GetInstance()
        {
            return new Microsoft.Data.SqlClient.SqlConnection(connectionString);
        }
    }
}
