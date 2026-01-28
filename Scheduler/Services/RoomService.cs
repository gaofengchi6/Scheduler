using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Scheduler.Data;
using Scheduler.Models;
namespace Scheduler.Services
{
    public class RoomService
    {
        public RoomService(){}

        // Add a room
        public static Room AddRoom(Room room, SchedulerContext context)
        {
            if (context.Rooms.Any(r => r.Name == room.Name))
                throw new InvalidOperationException("Room name must be unique.");

            context.Rooms.Add(room);
            context.SaveChanges();
            return room;
        }

        // Check room availability during a period
        public static bool IsRoomAvailable(int roomId, DateTime start, DateTime end, SchedulerContext context)
        {
            var room = context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) throw new KeyNotFoundException("Room not found.");
            return room.IsAvailable(start, end);
        }

        // Reserve a room timeslot, if room not available within the timeslot then reserve fails
        public static RegistrationResult ReserveRoom(int roomId, TimeSlot timeSlot, SchedulerContext context)
        {
            var room = context.Rooms.Include(r => r.ReservedTimeSlots).FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) return new RegistrationResult(false, "no such room");

            else if (!room.IsAvailable(timeSlot.Start, timeSlot.End))
                return new RegistrationResult(false, "Room is not available during the requested timeslot.");

            else
            {
                room.ReserveTimeSlot(timeSlot);
                context.SaveChanges();
                return new RegistrationResult(true, "Room registration successful");
            }
        }
        // Get Room by name
        public static Room GetRequiredRoomByName(string name, SchedulerContext context)
        {
            var room = context.Rooms
                .Include(r => r.ReservedTimeSlots)
                .FirstOrDefault(r => r.Name.ToLower() == name.ToLower());
            if (room == null)
                throw new KeyNotFoundException($"Room with name '{name}' not found.");
            return room;
        }

        // Get all existing rooms
        public static List<Room> GetAllRooms(SchedulerContext context)
        {
            return context.Rooms.ToList();
        }
    }

}