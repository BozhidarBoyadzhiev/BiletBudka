using TransportProject.PL.Controllers;

namespace TransportProject.PL.Views
{
    public class MainMenu
    {
        public static void NavBar(string title = "BiletBudka")
        {
            Console.ForegroundColor = ConsoleColor.White;
            int titleLength = GetTitleLength(title);

            int totalLength = 121;

            int spacesBefore = (totalLength - titleLength - 38) / 2;
            int spacesAfter = totalLength - titleLength - 38 - spacesBefore;

            string spaces = new string(' ', spacesBefore);

            Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
            if (LogInMenu.userSession && LogInMenu.userType != "user") Console.WriteLine($"║{spaces} Welcome to Admin Panel  {new string(' ', spacesAfter - 1)} ║");
            else if (LogInMenu.userSession) Console.WriteLine($"║{spaces} Welcome {LogInMenu.userName} to BiletBudka  {new string(' ', spacesAfter - 1)} ║");
            else Console.WriteLine($"║{spaces} {title} {new string(' ', spacesAfter)} ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                              To go back press \"Escape\"                               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            if (LogInMenu.userSession && LogInMenu.userType != "user")
                Console.WriteLine("║   1. Manage Accounts      2. Manage Tickets      3. Activit Log       4. Log Out     ║");
            else if (LogInMenu.userSession)
                Console.WriteLine("║   1. My Tickets        2. Delete my account        3. Browse          4. Log Out     ║");
            else
                Console.WriteLine("║      1. Sign Up           2. Log In              3. Browse             4. Exit       ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════════════╝");
        }
        public static void HandleMenuOption(char option)
        {
            AccountController accountInstance = AccountController.GetInstance();
            TicketController ticketInstance = TicketController.GetInstance();
            ManageTicketsController mTicketsInstance = ManageTicketsController.GetInstance();
            ActivityLogController aLogInstance = ActivityLogController.GetInstance();

            switch (option)
            {
                case '1':
                    HandleOptionOne(accountInstance, ticketInstance, mTicketsInstance);
                    break;

                case '2':
                    HandleOptionTwo(accountInstance, ticketInstance, mTicketsInstance, aLogInstance);
                    break;

                case '3':
                    HandleOptionThree(accountInstance, ticketInstance, aLogInstance);
                    break;

                case '4':
                    HandleLogOut(aLogInstance);
                    break;

                default:
                    ShowMainMenu();
                    break;
            }
        }

        private static void HandleOptionOne(AccountController accountInstance, TicketController ticketInstance, ManageTicketsController mTicketsInstance)
        {
            if (LogInMenu.userSession && LogInMenu.userType != "user")
                accountInstance.ShowManageAccounts();
            else if (LogInMenu.userSession)
                ticketInstance.ShowProfileMenu();
            else
                accountInstance.ShowSignUpMenu();
        }

        private static void HandleOptionTwo(AccountController accountInstance, TicketController ticketInstance, ManageTicketsController mTicketsInstance, ActivityLogController aLogInstance)
        {
            if (LogInMenu.userSession && LogInMenu.userType != "user")
                mTicketsInstance.ShowManageTickets();
            else if (LogInMenu.userSession)
                HandleAccountDeletion(accountInstance, aLogInstance);
            else
                accountInstance.ShowLoginMenu();
        }

        private static void HandleOptionThree(AccountController accountInstance, TicketController ticketInstance, ActivityLogController aLogInstance)
        {
            if (LogInMenu.userSession && LogInMenu.userType != "user")
                aLogInstance.ShowActivityLogs();
            else
                ticketInstance.ShowBrowseMenu();
        }

        private static void HandleAccountDeletion(AccountController accountInstance, ActivityLogController aLogInstance)
        {
            Console.Write("Are you sure you want to delete your account? \nIf you want to delete your account, press 'y' \nIf you want to cancel the deletion, press any button\n");
            ConsoleKeyInfo confirmation = Console.ReadKey(true);

            if (confirmation.Key == ConsoleKey.Y)
            {
                aLogInstance.CreateActivity(LogInMenu.userId, "User has deleted his account.");
                accountInstance.DeleteAccount(LogInMenu.userName);
                LogInMenu.userSession = false;
                LogInMenu.userName = "";
            }

            ShowMainMenu();
        }

        private static void HandleLogOut(ActivityLogController aLogInstance)
        {
            if (LogInMenu.userSession)
            {
                aLogInstance.CreateActivity(LogInMenu.userId, "User has logged out");
                LogInMenu.userSession = false;
                ShowMainMenu();
            }
            Environment.Exit(0);
        }

        private static int GetTitleLength(string title)
        {
            if (LogInMenu.userSession && LogInMenu.userType != "user")
                return "Welcome to Admin Panel".Length;
            else if (LogInMenu.userSession)
                return $"Welcome {LogInMenu.userName} to BiletBudka".Length;

            return title.Length;
        }

        public static void ShowMainMenu(string title = "BiletBudka")
        {
            Console.Clear();
            NavBar(title);

            if (title == "BiletBudka")
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                HandleMenuOption(keyInfo.KeyChar);
            }
        }
    }
}