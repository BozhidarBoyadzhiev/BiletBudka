using Microsoft.Data.SqlClient;
using TransportProject.SqlConnection.Data;
using System.Data.SqlTypes;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public interface IActivityLogRepository
    {
        List<ActivityLog> GetActivityLog();
        void AddActivity(int userId, string activity, SqlDateTime timestamp);
    }

    public class ActivityLogRepository : IActivityLogRepository
    {
        private static ActivityLogRepository instance = null;

        public static ActivityLogRepository GetInstance()
        {
            if (instance == null)
            {
                instance = new ActivityLogRepository();
            }

            return instance;
        }

        private ActivityLogRepository() { }

        // Map SqlDataReader to ActivityLog object
        public ActivityLog MapToActivityLog(SqlDataReader reader)
        {
            ActivityLog activityLog = new ActivityLog
            {
                LogId = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                Activity = reader.GetString(2),
                Timestamp = reader.GetSqlDateTime(3)
            };

            return activityLog;
        }

        // Retrieve all activity logs, ordered by LogId in descending order
        public List<ActivityLog> GetActivityLog()
        {
            List<ActivityLog> activityLogs = new List<ActivityLog>();

            string commandString = $"SELECT * FROM ActivityLog ORDER BY LogId DESC";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        activityLogs.Add(MapToActivityLog(reader));
                    }
                }
            }

            return activityLogs;
        }

        // Add a new activity log
        public void AddActivity(int userId, string activity, SqlDateTime timestamp)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = "INSERT INTO ActivityLog " +
                "([UserId],[Activity],[Timestamp]) " +
                "VALUES(@UserId,@Activity,@Timestamp)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@UserId", userId);
            command.Parameters.AddWithValue("@Activity", activity);
            command.Parameters.AddWithValue("@Timestamp", timestamp);

            command.ExecuteNonQuery();

            connection.Close();

        }
    }
}