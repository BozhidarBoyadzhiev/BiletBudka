namespace TransportProject.DAL.Models
{
    public class BoughtTicket
    {
        public int UserId { get; set; }
        public int TicketId { get; set; }
        public bool Passed { get; set; }

        public BoughtTicket()
        {
            UserId = 0;
            TicketId = 0;
            Passed = false;
        }
    }
}
