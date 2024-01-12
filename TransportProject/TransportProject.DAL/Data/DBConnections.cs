namespace TransportProject.SqlConnection.Data
{
    public class DBConnection
    {
        // Private constructor to prevent external instantiation
        private DBConnection() { }

        // Connection string for Azure SQL Database
        /*        
        private static string server = "transport-db-project.database.windows.net";
        private static string database = "transportDB";
        private static string username = "BPBoyadzhiev20";
        private static string password = "Azureparolatami12";

        private static string connectionString = $"Server=tcp:{server},1433;Initial Catalog={database};Persist Security Info=False;User ID={username};Password={password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
        */

        // Connection string for local development with SQL Server (localdb)
        private static string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=transportDB;Integrated Security=True;MultipleActiveResultSets=True";

        // Method to get a new instance of SqlConnection using the specified connection string
        public static Microsoft.Data.SqlClient.SqlConnection GetInstance()
        {
            return new Microsoft.Data.SqlClient.SqlConnection(connectionString);
        }
    }
}
