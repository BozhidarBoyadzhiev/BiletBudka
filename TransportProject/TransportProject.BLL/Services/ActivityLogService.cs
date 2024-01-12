using System.Data.SqlTypes;
using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private static ActivityLogService instance = null;
        private static ActivityLogRepository repositoryInstance = ActivityLogRepository.GetInstance();

        // Singleton pattern to ensure only one instance of ActivityLogService
        public static ActivityLogService GetInstance()
        {
            if (instance == null)
            {
                instance = new ActivityLogService();
            }

            return instance;
        }

        private ActivityLogService()
        {
        }

        // Retrieve all activity logs
        public List<ActivityLog> GetActivityLogs()
        {
            return repositoryInstance.GetActivityLog();
        }

        // Create a new activity log
        public void CreateActivity(int userId, string activity, SqlDateTime timestamp)
        {
            repositoryInstance.AddActivity(userId, activity, timestamp);
        }
    }
}
