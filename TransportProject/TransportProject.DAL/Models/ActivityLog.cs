using System.Data.SqlTypes;

namespace TransportProject.DAL.Models
{
    public class ActivityLog
    {
        public int LogId { get; set; }
        public int UserId { get; set; }
        public string Activity { get; set; }
        public SqlDateTime Timestamp { get; set; }

        public ActivityLog()
        {
            LogId = 0;
            UserId = 0;
            Activity = "No activity";
            Timestamp = new SqlDateTime();
        }
    }
}