using System;
using System.Collections.Generic;

namespace Scheduler.Models
{
    public enum EventCategory
    {
        Workshop,
        Seminar,
        Meeting,
        Training,
        Other
    }
    public enum Department
    {
        IT,
        Admission,
        Finance,
        General
    }
    public class Event
    {
        private const int DefaultMaxCapacity = 50;
        public int EventId { get; set; } 
        public string? Title { get; set; } 
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Room Room { get; set; } 
        public int RoomId { get; set; } 
        public EventCategory Category { get; set; } 
        public Department? Department { get; set; }
        public int MaxCapacity { get; set; }
        public int CurrentRegistrations { get; set; }
        public List<Reminder> Reminders { get; set; }
        public List<CheckIn> CheckIns { get; set; }

        public int? OrganizerId { get; set; }
        public Staff? Organizer { get; set; }

        



        public TimeSpan? DefaultReminderOffset { get; set; } = TimeSpan.FromMinutes(10); // Default reminder: 10 mins before

        public Event(string title, DateTime startTime, DateTime endTime, Room room, EventCategory category, Department? department)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be empty", nameof(title));
            
            if (startTime >= endTime)
                throw new ArgumentException("Start time must be before end time", nameof(startTime));
            Title = title;
            StartTime = startTime;
            EndTime = endTime;
            Room = room;
            Category = category;
            Department = department;
            CurrentRegistrations = 0;
            MaxCapacity = 50;
            Reminders = new List<Reminder>();
            CheckIns = new List<CheckIn>();
        }
        public Event() {}
        // Check if event is full
        public bool IsFull()
        {
            return CheckIns.Count >= MaxCapacity;
        }

    }

}
