using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using TransportProject.PL.Views;

namespace TransportProject.PL.Controllers
{
    public class ActivityLogController
    {
        private static ActivityLogController instance = null;
        private static ActivityLogService serviceInstance = ActivityLogService.GetInstance();
        private int selectedIndex = 0;
        private int scroll = 0;

        public static ActivityLogController GetInstance()
        {
            if (instance == null)
            {
                instance = new ActivityLogController();
            }

            return instance;
        }

        private ActivityLogController() { }

        public void ShowActivityLogs()
        {
            ActivityLogMenu.GetActivityLog();
        }

        public List<ActivityLog> GetActivityLogs()
        {
            return serviceInstance.GetActivityLogs();
        }

        public void CreateActivity(int userid, string activity)
        {
            DateTime currentDateTime = DateTime.Now;
            SqlDateTime timestamp = (SqlDateTime)currentDateTime;
            serviceInstance.CreateActivity(userid, activity, timestamp);
        }

        public void DisplayActivityInfo(ActivityLog activitylog, string username)
        {

            Console.WriteLine("╔════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║ {"LogId",-15}{"Username",-15}{"Activity",-20}{"Timestamp",-20} ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ {activitylog.LogId,-15}{username  ,-15}{activitylog.Activity,-20}{activitylog.Timestamp,-15:yyyy-MM-dd} ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════════╝");
        }

        public void DisplayActivityLog()
        {
            List<ActivityLog> activitylogs = GetActivityLogs();
            AccountController aController = AccountController.GetInstance();
            List<Account> accounts = aController.GetAccounts();

            foreach (var activitylog in activitylogs)
            {
                foreach (var account in accounts)
                {
                    if (activitylog.UserId == account.Id)
                        DisplayActivityInfo(activitylog, account.UserName);
                }
            }
        }
    }
}
