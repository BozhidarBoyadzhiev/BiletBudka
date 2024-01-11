using Microsoft.Data.SqlClient;
using StorageManagementSystem.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public class BoughtTicketRepository
    {
        private static BoughtTicketRepository instance = null;

        public static BoughtTicketRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new BoughtTicketRepository();
            }

            return instance;
        }

        private BoughtTicketRepository() { }

        // Map SqlDataReader to BoughtTicket object
        public BoughtTicket MapToBoughtTicket(SqlDataReader reader)
        {
            BoughtTicket ticket = new BoughtTicket
            {
                UserId = reader.GetInt32(0),
                TicketId = reader.GetInt32(1),
                Passed = reader.GetBoolean(2)
            };

            return ticket;
        }

        // Retrieve all tickets by user ID
        public List<BoughtTicket> GetAllTicketsByUserId(int userId)
        {
            List<BoughtTicket> tickets = new List<BoughtTicket>();

            string commandString = $"SELECT * FROM ReservedTickets WHERE UserId = {userId}";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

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

        // Add a new ticket
        public void AddTicket(int userId, int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = "INSERT INTO ReservedTickets " +
                "([UserId],[TicketId]) " +
                "VALUES(@UserId,@TicketId)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            command.ExecuteNonQuery();

            connection.Close();
        }

        // Mark a ticket as passed
        public void DeleteTicket(int userId, int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [UserId] = @UserId AND [TicketId] = @TicketId";

            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            command.ExecuteNonQuery();

            connection.Close();
        }

        // Mark all tickets with a specific ID as passed
        public void DeleteAllTicketsByTicketId(int ticketId)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [TicketId] = @TicketId";

            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@TicketId", ticketId);

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
}
