using System.Data.SqlTypes;
using TransportProject.BLL.Services;
using TransportProject.DAL.Models;
using TransportProject.PL.Views;

namespace TransportProject.PL.Controllers
{
    public class ActivityLogController : IActivityLogController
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

        // Show activity logs menu
        public void ShowActivityLogs()
        {
            ActivityLogMenu.GetActivityLog();
        }

        // Get all activity logs
        public List<ActivityLog> GetActivityLogs()
        {
            return serviceInstance.GetActivityLogs();
        }

        // Create a new activity log
        public void CreateActivity(int userId, string activity)
        {
            DateTime currentDateTime = DateTime.Now;
            SqlDateTime timestamp = (SqlDateTime)currentDateTime;
            serviceInstance.CreateActivity(userId, activity, timestamp);
        }

        // Display activity information
        public void DisplayActivityInfo(ActivityLog activityLog, string username)
        {
            Console.WriteLine($"║ {activityLog.LogId,-10} ║ {username,-15} ║ {activityLog.Activity,-45} ║ {activityLog.Timestamp,-23:yyyy-MM-dd} ║");
        }

        // Display the entire activity log
        public void DisplayActivityLog()
        {
            List<ActivityLog> activityLogs = GetActivityLogs();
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

            foreach (var activityLog in activityLogs)
            {
                foreach (var account in accounts)
                {
                    if (activityLog.UserId == account.Id)
                        DisplayActivityInfo(activityLog, account.UserName);
                }
            }

            // Print bottom border
            Console.WriteLine($"╚{new string('═', 12)}╩{new string('═', 17)}╩{new string('═', 47)}╩{new string('═', 25)}╝");
            Console.SetCursorPosition(0, 0);
        }
    }
}