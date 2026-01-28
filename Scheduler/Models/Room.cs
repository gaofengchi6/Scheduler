using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Interfaces;
using Scheduler.Data;

namespace Scheduler.Models{
    public enum RoomType
    {
        Office,
        Classroom
    }

    public abstract class Room : IResourceAvailability
    {
        public int RoomId { get; set; }
        public string Name { get; set; }

        public int Capacity { get; set; }
        public List<TimeSlot> ReservedTimeSlots { get; set; } = new List<TimeSlot>();
        public List<Event> Events { get; set; } = new();

        public Room() { }


        // check room availability
        public bool IsAvailable(DateTime start, DateTime end)
        {
            return !ReservedTimeSlots.Any(slot => slot.ConflictsWith(new TimeSlot(start, end)));
        }

        public void ReserveTimeSlot(TimeSlot slot)
        {
            ReservedTimeSlots.Add(slot);
        }

        public override string ToString()
        {
            return $"{Name} (ID: {RoomId})";
        }
        public string TypeName => this switch
        {
            Office => "Office",
            Classroom c => c.IsLab ? "Classroom (Lab)" : "Classroom",
            _ => "Unknown"
        };
        public void ReleaseTimeSlot(DateTime start, DateTime end, SchedulerContext context)
        {
            var slot = ReservedTimeSlots.FirstOrDefault(t => t.Start == start && t.End == end);

            if (slot != null)
            {
                ReservedTimeSlots.Remove(slot);
                context.RemoveTimeSlot(start, end, roomId: this.RoomId);
                context.SaveChanges();
            }
        }

    }
}