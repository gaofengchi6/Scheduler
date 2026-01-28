using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class TimeSlotModelTests
    {
        [TestMethod]
        public void TimeSlot_Constructor_SetsStartAndEndTimes()
        {
            // Arrange
            var start = DateTime.Now;
            var end = start.AddHours(2);

            // Act
            var timeSlot = new TimeSlot(start, end);

            // Assert
            Assert.AreEqual(start, timeSlot.Start);
            Assert.AreEqual(end, timeSlot.End);
        }

        [TestMethod]
        public void TimeSlot_ConflictsWith_ReturnsTrueForOverlappingTimeSlots()
        {
            // Arrange
            var baseTimeSlot = new TimeSlot(
                DateTime.Now.AddHours(1), 
                DateTime.Now.AddHours(3)
            );

            var overlappingTimeSlot1 = new TimeSlot(
                DateTime.Now, 
                DateTime.Now.AddHours(2)
            );

            var overlappingTimeSlot2 = new TimeSlot(
                DateTime.Now.AddHours(2), 
                DateTime.Now.AddHours(4)
            );

            // Act & Assert
            Assert.IsTrue(baseTimeSlot.ConflictsWith(overlappingTimeSlot1));
            Assert.IsTrue(baseTimeSlot.ConflictsWith(overlappingTimeSlot2));
        }
    }
}