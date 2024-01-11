using Microsoft.Data.SqlClient;
using StorageManagementSystem.SqlConnection.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using TransportProject.DAL.Models;

namespace TransportProject.DAL.Repositories
{
    public class ActivityLogRepository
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

        public ActivityLog MapToAccount(SqlDataReader reader)
        {
            ActivityLog activitylog = new ActivityLog();

            activitylog.LogId = reader.GetInt32(0);
            activitylog.UserId = reader.GetInt32(1);
            activitylog.Activity = reader.GetString(2);
            activitylog.Timestamp = reader.GetSqlDateTime(3);

            return activitylog;
        }

        public List<ActivityLog> GetActivityLog()
        {
            List<ActivityLog> activitylog = new List<ActivityLog>();

            string commandString = $"SELECT * FROM ActivityLog ORDER BY LogId DESC";

            using (Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(commandString, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        activitylog.Add(MapToAccount(reader));
                    }
                }
            }

            return activitylog;
        }

        public void AddActivity(int userid, string activity, SqlDateTime timestamp)
        {
            Microsoft.Data.SqlClient.SqlConnection connection = DBConnection.GetInstance();

            connection.Open();

            string commandString = $"INSERT INTO ActivityLog " +
                $"([UserId],[Activity],[Timestamp]) " +
                $"VALUES(@UserId,@Activity,@Timestamp)";

            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(commandString, connection);

            command.Parameters.AddWithValue("@UserId", userid);
            command.Parameters.AddWithValue("@Activity", activity);
            command.Parameters.AddWithValue("@Timestamp", timestamp);

            command.ExecuteNonQuery();
        }
    }
}
