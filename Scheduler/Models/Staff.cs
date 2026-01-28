using System;
using System.Collections.Generic;

namespace Scheduler.Models
{
    public class Staff : User
    {
        public int StaffId { get; set; }
        public Department? Department { get; set; }
        public List<Event> ManagedEvents { get; set; } = new();
        public Staff() {}


    }
}
