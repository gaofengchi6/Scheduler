using System.Collections.Generic;
using System;
using Scheduler.Models;
namespace Scheduler.Interfaces
{
    public interface IResourceAvailability
        {
            List<TimeSlot> ReservedTimeSlots { get; set; }
            bool IsAvailable(DateTime start, DateTime end);
            void ReserveTimeSlot(TimeSlot slot);
        }
}


        
