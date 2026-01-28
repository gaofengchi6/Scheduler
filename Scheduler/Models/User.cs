using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Interfaces;
using Scheduler.Data;
namespace Scheduler.Models
{
    public abstract class User : IResourceAvailability
    {
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public DateTime DateJoined { get; set; }

        public string HashedPassword { get; private set; }
        public List<CheckIn> CheckIns { get; set; } = new();
        public List<Reminder> Reminders { get; set; } = new();
        public List<TimeSlot> ReservedTimeSlots { get; set; } = new();

        public void SetPassword(string plainPassword)
        {
            HashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        }

        public bool VerifyPassword(string inputPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, HashedPassword);
        }

        public bool IsAvailable(DateTime start, DateTime end)
        {
            return !ReservedTimeSlots.Any(slot => slot.ConflictsWith(new TimeSlot(start, end)));
        }

        public void ReserveTimeSlot(TimeSlot slot)
        {
            ReservedTimeSlots.Add(slot);
        }
        public void ReleaseTimeSlot(DateTime start, DateTime end, SchedulerContext context)
        {
            var slot = ReservedTimeSlots.FirstOrDefault(t => t.Start == start && t.End == end);

            if (slot != null)
            {
                ReservedTimeSlots.Remove(slot);
                context.RemoveTimeSlot(start, end, userId: this.UserId);
                context.SaveChanges();
            }
        }
    }


}

