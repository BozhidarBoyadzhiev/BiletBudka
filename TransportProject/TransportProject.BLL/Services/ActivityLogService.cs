using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.DAL.Models;
using TransportProject.DAL.Repositories;

namespace TransportProject.BLL.Services
{
    public class ActivityLogService
    {
        private static ActivityLogService instance = null;
        private static ActivityLogRepository repositoryInstance = ActivityLogRepository.GetInstance();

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

        public List<ActivityLog> GetActivityLogs()
        {
            return repositoryInstance.GetActivityLog();
        }

        public void CreateActivity(int userid, string activity, SqlDateTime timestamp)
        {
            repositoryInstance.AddActivity(userid, activity, timestamp);
        }
    }
}
