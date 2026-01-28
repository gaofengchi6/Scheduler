using System;
using System.Collections.Generic;

namespace Scheduler.Models
{
    // Checkin is us as a record of user registration.
    public class CheckIn
    {
        public int CheckInId { get; set; }
        public DateTime CheckInTime { get; set; }

        public Event Event { get; set; }
        public int EventId { get; set; }

        public User User { get; set; }
        public int UserId { get; set; }
        public Staff? Staff { get; set; }
        public Client? Client { get; set; }



        public CheckIn(int checkInId, int userId, Event evt)
        {
            if (evt.IsFull())
            {
                throw new InvalidOperationException("Check-in failed: Event is full/");
            }
            DateTime now = DateTime.Now;
            if (now > evt.StartTime)
            {
                throw new InvalidOperationException("Check-in failed: Must be within event start and end time.");
            }
            CheckInId = checkInId;
            UserId = userId;
            EventId = evt.EventId;
            CheckInTime = now;
            Event = evt;
        }


        public CheckIn() { }

    }
}
