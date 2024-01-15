using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using TransportProject.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    // Implementation of the ITicketRepository interface
    public class TicketRepository : ITicketRepository
    {
        // Singleton instance to ensure a single repository instance is used throughout the application
        private static TicketRepository instance = null;

        // Method to get the singleton instance of TicketRepository
        public static TicketRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new TicketRepository();
            }

            return instance;
        }

        // Private constructor to prevent external instantiation
        private TicketRepository() { }

        // Retrieves all tickets from the database
        public List<Ticket> GetAllTickets()
        {
            List<Ticket> tickets = new List<Ticket>();

            // SQL query to select all tickets from the Tickets table
            string commandString = $"SELECT * FROM Tickets ORDER BY TicketId DESC";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                // Executes the SQL query and populates the list of tickets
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

        // Retrieves a specific ticket by its id from the database
        public List<Ticket> GetTicketById(int id)
        {
            List<Ticket> ticket = new List<Ticket>();

            // SQL query to select a ticket with a specific id from the Tickets table
            string commandString = $"SELECT * FROM [Tickets] WHERE [TicketId]='{id}'";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                // Executes the SQL query and populates the list with the result
                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ticket.Add(MapToTicket(reader));
                    }
                }
            }

            return ticket;
        }

        // Adds a new ticket to the database
        public void AddTicket(string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            // SQL command to insert a new row into the Tickets table
            string commandString = $"INSERT INTO Tickets " +
                $"([TypeOfVehicle],[DeparturePlace],[ArrivalPlace],[TicketPrice],[DepartureDate],[ArrivalDate],[Passed]) " +
                $"VALUES(@TypeOfVehicle,@DeparturePlace,@ArrivalPlace,@TicketPrice,@DepartureDate,@ArrivalDate,@Passed)";

            SqlCommand command = new SqlCommand(commandString, connection);

            // Set parameter values for the SQL command
            command.Parameters.AddWithValue("@TypeOfVehicle", typeofvehicle);
            command.Parameters.AddWithValue("@DeparturePlace", depPlace);
            command.Parameters.AddWithValue("@ArrivalPlace", arrivPlace);
            command.Parameters.AddWithValue("@TicketPrice", price);
            command.Parameters.AddWithValue("@DepartureDate", depTime);
            command.Parameters.AddWithValue("@ArrivalDate", arrivDate);
            command.Parameters.AddWithValue("@Passed", passed);

            // Executes the SQL command to add the ticket
            command.ExecuteNonQuery();
        }

        // Updates an existing ticket in the database
        public void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            // SQL command to update a row in the Tickets table based on ticketId
            string commandString = "UPDATE [Tickets] SET " +
                "[TypeOfVehicle] = @TypeOfVehicle, " +
                "[DeparturePlace] = @DeparturePlace, " +
                "[ArrivalPlace] = @ArrivalPlace, " +
                "[TicketPrice] = @TicketPrice, " +
                "[DepartureDate] = @DepartureDate, " +
                "[ArrivalDate] = @ArrivalDate, " +
                "[Passed] = @Passed " +
                "WHERE [TicketId] = @TicketId";

            connection.Open();

            SqlCommand command = new SqlCommand(commandString, connection);

            // Set parameter values for the SQL command
            command.Parameters.AddWithValue("@TypeOfVehicle", typeofvehicle);
            command.Parameters.AddWithValue("@DeparturePlace", depPlace);
            command.Parameters.AddWithValue("@ArrivalPlace", arrivPlace);
            command.Parameters.AddWithValue("@TicketPrice", price);
            command.Parameters.AddWithValue("@DepartureDate", depTime);
            command.Parameters.AddWithValue("@ArrivalDate", arrivDate);
            command.Parameters.AddWithValue("@Passed", passed);
            command.Parameters.AddWithValue("@TicketId", id);

            // Executes the SQL command to update the ticket
            command.ExecuteNonQuery();

            connection.Close();
        }

        // Marks a ticket as passed in the database
        public void DeleteTicket(int id)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            // SQL command to update the Passed status for a specific ticketId
            string commandString = "UPDATE [Tickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [TicketId] = @TicketId";

            connection.Open();

            SqlCommand command = new SqlCommand(commandString, connection);

            // Set parameter values for the SQL command
            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@TicketId", id);

            // Executes the SQL command to mark the ticket as passed
            command.ExecuteNonQuery();

            connection.Close();
        }

        // Maps the data from a SqlDataReader to a Ticket object
        private Ticket MapToTicket(SqlDataReader reader)
        {
            Ticket ticket = new Ticket();

            // Populate Ticket object properties from SqlDataReader
            ticket.Id = reader.GetInt32(0);
            ticket.TypeOfVehicle = reader.GetString(1);
            ticket.DeparturePlace = reader.GetString(2);
            ticket.ArrivalPlace = reader.GetString(3);
            ticket.TicketPrice = reader.GetDouble(4);
            ticket.DepartureDate = reader.GetSqlDateTime(5);
            ticket.ArrivalDate = reader.GetSqlDateTime(6);
            ticket.Passed = reader.GetBoolean(7);

            return ticket;
        }
    }
}