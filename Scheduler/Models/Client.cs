namespace Scheduler.Models
{
    public class Client : User
    {
        public int ClientId { get; set; }
        public EventCategory? PreferredEventCategory { get; set; } 
        public Client() {}
        
    }
}
