using TransportProject.PL.Controllers;

namespace TransportProject.PL.Run
{
    public class Source
    {
        static void Main(string[] args)
        {
            AccountController controllerInstance = AccountController.GetInstance();

            controllerInstance.ShowMainMenu();
        }
    }
}