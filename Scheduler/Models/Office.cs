using System;
namespace Scheduler.Models
{
     public class Office : Room
    {
        public int OfficeId { get; set; }
        public Department Department{ get; set; }
        
        public Office() {}

    }
}