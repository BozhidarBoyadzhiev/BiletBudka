using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using TransportProject.SqlConnection.Data;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public interface ITicketRepository
    {
        List<Ticket> GetAllTickets();
        List<Ticket> GetTicketById(int id);
        void AddTicket(string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false);
        void DeleteTicket(int id);
    }

    public class TicketRepository : ITicketRepository
    {
        private static TicketRepository instance = null;

        public static TicketRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new TicketRepository();
            }

            return instance;
        }

        private TicketRepository() { }

        public List<Ticket> GetAllTickets()
        {
            List<Ticket> tickets = new List<Ticket>();

            string commandString = $"SELECT * FROM Tickets";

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

        public List<Ticket> GetTicketById(int id)
        {
            List<Ticket> ticket = new List<Ticket>();

            string commandString = $"SELECT * FROM [Tickets] WHERE [TicketId]='{id}'";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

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

        public void AddTicket(string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = $"INSERT INTO Tickets " +
                $"([TypeOfVehicle],[DeparturePlace],[ArrivalPlace],[TicketPrice],[DepartureDate],[ArrivalDate],[Passed]) " +
                $"VALUES(@TypeOfVehicle,@DeparturePlace,@ArrivalPlace,@TicketPrice,@DepartureDate,@ArrivalDate,@Passed)";

            SqlCommand command = new SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@TypeOfVehicle", typeofvehicle);
            command.Parameters.AddWithValue("@DeparturePlace", depPlace);
            command.Parameters.AddWithValue("@ArrivalPlace", arrivPlace);
            command.Parameters.AddWithValue("@TicketPrice", price);
            command.Parameters.AddWithValue("@DepartureDate", depTime);
            command.Parameters.AddWithValue("@ArrivalDate", arrivDate);
            command.Parameters.AddWithValue("@Passed", passed);

            command.ExecuteNonQuery();
        }

        public void UpdateTicket(int id, string typeofvehicle, string depPlace, string arrivPlace, double price, SqlDateTime depTime, SqlDateTime arrivDate, bool passed = false)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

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

            command.Parameters.AddWithValue("@TypeOfVehicle", typeofvehicle);
            command.Parameters.AddWithValue("@DeparturePlace", depPlace);
            command.Parameters.AddWithValue("@ArrivalPlace", arrivPlace);
            command.Parameters.AddWithValue("@TicketPrice", price);
            command.Parameters.AddWithValue("@DepartureDate", depTime);
            command.Parameters.AddWithValue("@ArrivalDate", arrivDate);
            command.Parameters.AddWithValue("@Passed", passed);
            command.Parameters.AddWithValue("@TicketId", id);

            command.ExecuteNonQuery();

            connection.Close();
        }

        public void DeleteTicket(int id)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            string commandString = "UPDATE [Tickets] SET " +
                "[Passed] = @Passed " +
                "WHERE [TicketId] = @TicketId";


            connection.Open();

            SqlCommand command = new SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@Passed", 1);
            command.Parameters.AddWithValue("@TicketId", id);

            command.ExecuteNonQuery();

            connection.Close();
        }

        private Ticket MapToTicket(SqlDataReader reader)
        {
            Ticket ticket = new Ticket();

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