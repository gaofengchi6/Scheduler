using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using Scheduler.Data;
using Scheduler.Models;
namespace Scheduler.Services
{
    public class EventService
    {
        public EventService()
        {

        }


        // Get all existing Event
        public static List<Event> GetAllEvents(SchedulerContext context)
        {
            return context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .ToList();
        }
        //Creating an event
        public static void CreateEvent(string title, DateTime startTime, DateTime endTime, Room location, EventCategory category, Department department, SchedulerContext context, Staff organizer)
        {
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Title is required");
            }

            if (location == null)
            {
                throw new ArgumentException("Location is required");
            }

            if (organizer == null)
            {
                throw new ArgumentException("Organizer is required");
            }

            if (startTime >= endTime)
            {
                throw new ArgumentException("End time must be after start time");
            }

            if (startTime < DateTime.Now)
            {
                throw new ArgumentException("Cannot create events in the past");
            }

            TimeSpan duration = endTime - startTime;

            if (duration < TimeSpan.FromMinutes(15))
            {
                throw new ArgumentException("Event duration must be at least 15 minutes.");
            }

            if (duration > TimeSpan.FromHours(12))
            {
                throw new ArgumentException("Event duration cannot exceed 12 hours.");
            }

            if (!Enum.IsDefined(typeof(EventCategory), category))
            {
                throw new ArgumentException($"{category} is not valid.");
            }

            if (!Enum.IsDefined(typeof(Department), department))
            {
                throw new ArgumentException($"{department} is not valid.");
            }

            var evt = new Event
            {
                Title = title,
                StartTime = startTime,
                EndTime = endTime,
                Room = location,
                RoomId = location.RoomId,
                Category = category,
                Department = department,
                Organizer = organizer,
                OrganizerId = organizer.UserId,
                MaxCapacity = location.Capacity
            };
            context.Events.Add(evt);
            context.SaveChanges();
        }
        // Update an Event, will update all related timeslot, registered users will be unregistered from the event after update, will not update if there is room availability conflict
        public static UpdateEventResult UpdateEvent(Event evt, string title, DateTime newStartTime, DateTime newEndTime, Room newRoom, EventCategory category, Department? department, SchedulerContext context)
        {
            try
            {
                if (evt == null) throw new ArgumentNullException(nameof(evt));
                if (string.IsNullOrEmpty(title)) throw new ArgumentException("Title is required");
                if (newRoom == null) throw new ArgumentException("Location is required");
                if (newStartTime >= newEndTime) throw new ArgumentException("End time must be after start time");
                bool roomChanged = evt.RoomId != newRoom.RoomId;
                bool timeChanged = evt.StartTime != newStartTime || evt.EndTime != newEndTime;
                if (roomChanged || timeChanged)
                {
                    evt.Room.ReleaseTimeSlot(evt.StartTime, evt.EndTime, context);
                    context.SaveChanges();

                    if (timeChanged && !RoomService.IsRoomAvailable(newRoom.RoomId, newStartTime, newEndTime, context))
                    {
                        if (roomChanged)
                        {
                            RoomService.ReserveRoom(evt.RoomId, new TimeSlot(evt.StartTime, evt.EndTime), context);
                        }
                        return new UpdateEventResult(false, "Selected room not available");
                    }
                    var registeredUsers = GetUsersForEvent(evt, context);
                    foreach (var user in registeredUsers)
                    {
                        UserService.UnregisterUserFromEvent(user, evt, context);
                    }
                    RoomService.ReserveRoom(newRoom.RoomId, new TimeSlot(newStartTime, newEndTime), context);
                }
                evt.Title = title;
                evt.StartTime = newStartTime;
                evt.EndTime = newEndTime;
                evt.Room = newRoom;
                evt.RoomId = newRoom.RoomId;
                evt.Category = category;
                evt.Department = department;
                evt.CheckIns.Clear();
                evt.Reminders.Clear();
                context.SaveChanges();
                return new UpdateEventResult(true, $"Event updated successfully.");
            }
            catch (Exception ex)
            {
                return new UpdateEventResult(false, $"Failed to update event: {ex.Message}");
            }
        }
        
        // Helper Class for Update result
        public class UpdateEventResult
        {
            public bool Success { get; }
            public string Message { get; }
            public List<string> UnregisteredUsers { get; }

            public UpdateEventResult(bool success, string message, List<string> unregisteredUsers = null)
            {
                Success = success;
                Message = message;
                UnregisteredUsers = unregisteredUsers ?? new List<string>();
            }
        }

        // Remove an event and all related registrations, reminders
        public static void DeleteEvent(int eventId, SchedulerContext context)
        {
            var evt = context.Events
                .Include(e => e.CheckIns)
                    .ThenInclude(c => c.User)
                .Include(e => e.Reminders)
                .Include(e => e.Room)
                .FirstOrDefault(e => e.EventId == eventId);

            if (evt == null)
                throw new ArgumentException($"Event with ID {eventId} not found");

            try
            {
                foreach (var checkIn in evt.CheckIns)
                {
                    checkIn.User.ReleaseTimeSlot(evt.StartTime, evt.EndTime, context);
                }
                evt.Room.ReleaseTimeSlot(evt.StartTime, evt.EndTime, context);
                foreach (var reminder in evt.Reminders)
                {
                    reminder.CancelReminder();
                    context.Reminders.Remove(reminder);
                }
                context.CheckIns.RemoveRange(evt.CheckIns);
                context.Events.Remove(evt);

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to delete event and its dependencies", ex);
            }
        }

        // Filter from all events by category
        public static List<Event> FilterEventsByCategory(EventCategory category, SchedulerContext context)
        {
            return context.Events
                .Where(e => e.Category == category)
                .Include(e => e.Room)
                .ToList();
        }

        // Get an event according to eventId
        public static Event? GetEventById(int eventId, SchedulerContext context)
        {

            return context.Events
                .Include(e => e.Room)
                .Include(e => e.CheckIns)
                .FirstOrDefault(e => e.EventId == eventId);
        }

        // Get number of registration for an event
        public static int GetTotalCheckInForEvent(int eventId, SchedulerContext context)
        {
            return context.CheckIns.Count(c => c.EventId == eventId);
        }
        
        // Get a list of user who registered for the event
        public static List<User> GetUsersForEvent(Event evt, SchedulerContext context)
        {
            return
                 context.CheckIns
                .Where(c => c.EventId == evt.EventId)
                .Include(c => c.User)
                .Select(c => c.User)
                .OrderBy(u => u.Name)
                .ToList();
        }
    }
}
