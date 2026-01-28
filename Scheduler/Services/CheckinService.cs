using System;
using Scheduler.Models;
using Scheduler.Data;
using System.Linq;
namespace Scheduler.Services
{
    public class CheckInService
    {
        public CheckInService() { }
        // Adding a CheckIn record
        public static void AddCheckIn(Event evt, User user, SchedulerContext context)
        {
            var checkIn = new CheckIn
            {
                Event = evt,
                EventId = evt.EventId,
                User = user,
                UserId = user.UserId,
                CheckInTime = DateTime.Now
            };

            context.CheckIns.Add(checkIn);
            context.SaveChanges();
        }
        
        // Remove a Checkin 
        public static void RemoveCheckIn(User user, Event evt, SchedulerContext context)
        {
            var checkIn = context.CheckIns
                .FirstOrDefault(c => c.UserId == user.UserId && c.EventId == evt.EventId);

            if (checkIn != null)
            {
                context.CheckIns.Remove(checkIn);
            }
        }

        
    }

}