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
            Console.WriteLine($"║ {activitylog.LogId,-10} ║ {username,-15} ║ {activitylog.Activity,-45} ║ {activitylog.Timestamp,-23:yyyy-MM-dd} ║");
        }

        public void DisplayActivityLog()
        {
            List<ActivityLog> activitylogs = GetActivityLogs();
            AccountController aController = AccountController.GetInstance();
            List<Account> accounts = aController.GetAccounts();

            // Define constant values for table headers
            const string logIdHeader = "LogId";
            const string usernameHeader = "Username";
            const string activityHeader = "Activity";
            const string timestampHeader = "Timestamp";


            // Print table headers
            Console.WriteLine($"╔{new string('═', 12)}╦{new string('═', 17)}╦{new string('═', 47)}╦{new string('═', 25)}╗");
            Console.WriteLine($"║ {logIdHeader,-10} ║ {usernameHeader,-15} ║ {activityHeader,-45} ║ {timestampHeader,-23} ║");
            Console.WriteLine($"╠{new string('═', 12)}╬{new string('═', 17)}╬{new string('═', 47)}╬{new string('═', 25)}╣");

            foreach (var activitylog in activitylogs)
            {
                foreach (var account in accounts)
                {
                    if (activitylog.UserId == account.Id)
                        DisplayActivityInfo(activitylog, account.UserName);
                }
            }

            // Print bottom border
            Console.WriteLine($"╚{new string('═', 12)}╩{new string('═', 17)}╩{new string('═', 47)}╩{new string('═', 25)}╝");
            Console.SetCursorPosition(0, 0);
        }

    }
}
