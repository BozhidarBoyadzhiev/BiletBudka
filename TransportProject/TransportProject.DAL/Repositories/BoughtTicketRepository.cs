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

        public BoughtTicket MapToTicket(SqlDataReader reader)
        {
            BoughtTicket ticket = new BoughtTicket();

            ticket.UserId = reader.GetInt32(0);
            ticket.TicketId = reader.GetInt32(1);
            ticket.Passed = reader.GetBoolean(2);

            return ticket;
        }

        public List<BoughtTicket> GetAllTicketsByUserId(int id)
        {
            List<BoughtTicket> tickets = new List<BoughtTicket>();

            string commandString = $"SELECT * FROM ReservedTickets WHERE UserId = {id}";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(MapToTicket(reader));
                    }
                }
            }

            return tickets;
        }

        public void AddTicket(int userid, int ticketid)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = $"INSERT INTO ReservedTickets " +
                $"([UserId],[TicketId]) " +
                $"VALUES(@UserId,@TicketId)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@UserId", userid);
            command.Parameters.AddWithValue("@TicketId", ticketid);

            command.ExecuteNonQuery();
        }


        public void DeleteTicket(int userid, int ticketid)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [UserId] = @UserId AND [Ticketid] = @TicketId";


            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@UserId", userid);
            command.Parameters.AddWithValue("@TicketId", ticketid);

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void DeleteAllTicketsByTicketId(int ticketid)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [ReservedTickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [Ticketid] = @TicketId";


            connection.Open();

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@TicketId", ticketid);

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
}
