using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
using Microsoft.EntityFrameworkCore;


namespace Scheduler.Services
{
    public class UserService
    {
        // Register a user for an event, add default reminder, add registration record(checkin)
        public static RegistrationResult RegisterUserForEvent(User user, Event evt, SchedulerContext context, NotificationService notificationService)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (evt == null)
                throw new ArgumentNullException(nameof(evt));
            if (evt.StartTime < DateTime.Now)
                return new RegistrationResult(false, "Cannot register for past events");

            if (context.CheckIns.Any(e =>
                e.UserId == user.UserId && e.EventId == evt.EventId))
            {
                return new RegistrationResult(false, "You're already registered for this event");
            }

            var timeSlot = new TimeSlot(evt.StartTime, evt.EndTime);
            if (!user.IsAvailable(evt.StartTime, evt.EndTime))
            {
                return new RegistrationResult(false, "You're not available during this event");
            }

            try
            {
                CheckInService.AddCheckIn(evt, user, context);
                user.ReserveTimeSlot(timeSlot);
                ReminderService.CreateDefaultReminderForEvent(evt, user, context, notificationService);

                return new RegistrationResult(true,
                    $"Successfully registered for: {evt.Title}\n" +
                    $"Reminder set for {evt.StartTime - evt.DefaultReminderOffset}");
            }
            catch (Exception ex)
            {
                return new RegistrationResult(false,
                    $"Registration failed: {ex.Message}");
            }
        }

        // Just a helper class
        public class RegistrationResult
        {
            public bool Success { get; }
            public string Message { get; } 

            public RegistrationResult(bool success, string message)
            {
                Success = success;
                Message = message;
            }
        }

        // Unregister a user from an event, delete related checkin and reminder
        public static UnregistrationResult UnregisterUserFromEvent(User user, Event evt, SchedulerContext context)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (evt == null)
                throw new ArgumentNullException(nameof(evt));

            try
            {
                CheckInService.RemoveCheckIn(user, evt, context);
                user.ReleaseTimeSlot(evt.StartTime, evt.EndTime, context);
                ReminderService.RemoveReminderForEvent(user, evt, context);

                context.SaveChanges();

                return new UnregistrationResult(true,
                    $"Successfully unregistered from: {evt.Title}");
            }
            catch (Exception ex)
            {
                return new UnregistrationResult(false,
                    $"Unregistration failed: {ex.Message}");
            }
        }
        // Helper class
        public class UnregistrationResult
        {
            public bool Success { get; }
            public string Message { get; }

            public UnregistrationResult(bool success, string message)
            {
                Success = success;
                Message = message;
            }
        }




        // Get user using according to userId
        public static User GetUserById(int userId, SchedulerContext context)
        {
            return context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserId == userId);
        }


        public static User GetUserByUsername(string username, SchedulerContext context)
        {
            return context.Users
                .Include(u => u.CheckIns)
                .Include(u => u.Reminders)
                .FirstOrDefault(u => u.UserName == username);
        }


        public static void DeleteUser(User user, SchedulerContext context)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }

            context.Users.Remove(user);
            context.SaveChanges();
        }

        public static List<User> GetAllUsers(SchedulerContext context)
        {
            return context.Users.ToList();
        }

        public static void UpdateUser(User user, SchedulerContext context)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            context.Users.Update(user);
            context.SaveChanges();
        }


        public static void AddUser(User user, SchedulerContext context)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null");
            }

            context.Users.Add(user);
            context.SaveChanges();
        }

        public static User AuthenticateUser(string username, string password, string role, SchedulerContext context)
        {
            var user = context.Users.FirstOrDefault(u => u.UserName == username);
            if (user == null || !user.VerifyPassword(password))
                return null;


            return role.ToLower() switch
            {
                "staff" when user is Staff staff =>
                    context.Users
                        .OfType<Staff>()
                        .Include(s => s.ManagedEvents)
                        .FirstOrDefault(u => u.UserId == user.UserId),
                "client" when user is Client client =>
                    context.Users
                        .OfType<Client>()
                        .FirstOrDefault(u => u.UserId == user.UserId),
                _ => null
            };
        }


        public static string RegisterStaff(string name, string username, string email, Department? department, string password, SchedulerContext context)
        {
            var staff = new Staff
            {
                Name = name,
                UserName = username,
                Email = email,
                Department = department,
                DateJoined = DateTime.Now,
                Role = "Staff"
            };

            staff.SetPassword(password);

            context.Users.Add(staff);
            context.SaveChanges();

            return $"Registration Successful! Your ID is: {staff.UserId}";
        }

        public static string RegisterClient(string name, string username, string email, EventCategory? eventCategory, string password, SchedulerContext context)
        {
            var client = new Client
            {
                Name = name,
                UserName = username,
                Email = email,
                PreferredEventCategory = eventCategory,
                DateJoined = DateTime.Now,
                Role = "Client"
            };
            client.SetPassword(password);
            context.Users.Add(client);
            context.SaveChanges();

            return $"Registration Successful! Your ID is: {client.UserId}";
        }
        public static void DeleteAccount(User user, SchedulerContext context)
        {
            try
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting account: {ex.Message}");
            }
        }
        public static List<Event> GetRegisteredEventsForUser(int userId, SchedulerContext context)
        {
            return context.CheckIns
                .Where(c => c.UserId == userId)
                .Include(c => c.Event)
                    .ThenInclude(e => e.Room)
                .Include(c => c.Event)
                    .ThenInclude(e => e.Organizer)
                .Select(c => c.Event)
                .OrderByDescending(e => e.StartTime)
                .ToList();
        }





    }
}
        public class RegistrationResult
        {
            public bool Success { get; }
            public string Message { get; } // just a helper class
            
            public RegistrationResult(bool success, string message)
            {
                Success = success;
                Message = message;
            }
        }
