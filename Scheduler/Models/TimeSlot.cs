using System;
 namespace Scheduler.Models{

    public class TimeSlot
    {
        public int TimeSlotId { get; set; } 
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public TimeSlot(DateTime start, DateTime end)
        {
            Start = start;
            End = end;
        }
        // Check if Timeslots conflict
        public bool ConflictsWith(TimeSlot other)
        {
            return Start < other.End && End > other.Start;
        }
        public int? RoomId { get; set; }    
        public Room? Room { get; set; }

        public int? UserId { get; set; }     
        public User? User { get; set; }
    }
 }
 