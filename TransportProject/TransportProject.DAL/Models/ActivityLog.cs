using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public override string ToString()
        {
            return LogId + "," + UserId + "," + Activity + "," + Timestamp;
        }
    }
}