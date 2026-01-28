using System;
using System.Collections.Generic;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class RoomModelTests
    {
        [TestMethod]
        public void Room_IsAvailable_ReturnsTrueWhenNoConflictingTimeSlots()
        {
            // Arrange
            var room = new Classroom 
            { 
                ReservedTimeSlots = new List<TimeSlot>()
            };

            var testTimeSlot = new TimeSlot(
                DateTime.Now.AddDays(1), 
                DateTime.Now.AddDays(1).AddHours(2)
            );

            // Act
            var isAvailable = room.IsAvailable(testTimeSlot.Start, testTimeSlot.End);

            // Assert
            Assert.IsTrue(isAvailable);
        }

        [TestMethod]
        public void Room_IsAvailable_ReturnsFalseWhenTimeSlotConflicts()
        {
            // Arrange
            var existingTimeSlot = new TimeSlot(
                DateTime.Now.AddDays(1), 
                DateTime.Now.AddDays(1).AddHours(2)
            );

            var room = new Classroom 
            { 
                ReservedTimeSlots = new List<TimeSlot> { existingTimeSlot }
            };

            var conflictingTimeSlot = new TimeSlot(
                DateTime.Now.AddDays(1).AddHours(1), 
                DateTime.Now.AddDays(1).AddHours(3)
            );

            // Act
            var isAvailable = room.IsAvailable(conflictingTimeSlot.Start, conflictingTimeSlot.End);

            // Assert
            Assert.IsFalse(isAvailable);
        }

        [TestMethod]
        public void Room_ReserveTimeSlot_AddsTimeSlotToReservedSlots()
        {
            // Arrange
            var room = new Classroom 
            { 
                ReservedTimeSlots = new List<TimeSlot>()
            };

            var timeSlot = new TimeSlot(
                DateTime.Now.AddDays(1), 
                DateTime.Now.AddDays(1).AddHours(2)
            );

            // Act
            room.ReserveTimeSlot(timeSlot);

            // Assert
            Assert.AreEqual(1, room.ReservedTimeSlots.Count);
            Assert.IsTrue(room.ReservedTimeSlots.Contains(timeSlot));
        }
    }
}