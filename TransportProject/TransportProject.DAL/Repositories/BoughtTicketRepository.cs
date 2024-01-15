using Microsoft.Data.SqlClient;
using TransportProject.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    // Implementation of the IBoughtTicketRepository interface
    public class BoughtTicketRepository : IBoughtTicketRepository
    {
        // Singleton instance to ensure a single repository instance is used throughout the application
        private static BoughtTicketRepository instance = null;

        // Method to get the singleton instance of BoughtTicketRepository
        public static BoughtTicketRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new BoughtTicketRepository();
            }

            return instance;
        }

        // Private constructor to prevent external instantiation
        private BoughtTicketRepository() { }

        // Retrieves all tickets for a given user from the database
        public List<BoughtTicket> GetAllTicketsByUserId(int userId)
        {
            List<BoughtTicket> tickets = new List<BoughtTicket>();

            // SQL query to select all reserved tickets for a specific user
            string commandString = $"SELECT * FROM ReservedTickets WHERE UserId = {userId} ORDER BY TicketId DESC";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                // Executes the SQL query and populates the list of bought tickets
                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(MapToBoughtTicket(reader));
                    }
                }
            }

            return tickets;
        }

        // Adds a new ticket for a user to the database
        public void AddTicket(int userId, int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            // SQL command to insert a new row into the ReservedTickets table
            string commandString = "INSERT INTO ReservedTickets " +
                "([UserId],[TicketId]) " +
                "VALUES(@UserId,@TicketId)";

            SqlCommand command = new SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            // Executes the SQL command to add the ticket
            command.ExecuteNonQuery();

            connection.Close();
        }

        // Marks a ticket as passed for a specific user and ticket
        public void DeleteTicket(int userId, int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            // SQL command to update the Passed status for a specific user and ticket
            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [UserId] = @UserId AND [TicketId] = @TicketId";

            connection.Open();

            SqlCommand command = new SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            // Executes the SQL command to mark the ticket as passed
            command.ExecuteNonQuery();

            connection.Close();
        }

        // Marks all tickets with a specific ticketId as passed
        public void DeleteAllTicketsByTicketId(int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            // SQL command to update the Passed status for all tickets with a specific ticketId
            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [TicketId] = @TicketId";

            connection.Open();

            SqlCommand command = new SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            // Executes the SQL command to mark all tickets as passed
            command.ExecuteNonQuery();

            connection.Close();
        }

        // Maps the data from a SqlDataReader to a BoughtTicket object
        private BoughtTicket MapToBoughtTicket(SqlDataReader reader)
        {
            BoughtTicket ticket = new BoughtTicket
            {
                UserId = reader.GetInt32(0),
                TicketId = reader.GetInt32(1),
                Passed = reader.GetBoolean(2)
            };

            return ticket;
        }
    }
}
