using System;
using System.Collections.Generic;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class EventModelTests
    {
        [TestMethod]
        public void Event_IsFull_ReturnsTrueWhenCheckInsEqualMaxCapacity()
        {
            // Arrange
            var evt = new Event 
            { 
                MaxCapacity = 5,
                CheckIns = new List<CheckIn>
                {
                    new CheckIn(), 
                    new CheckIn(), 
                    new CheckIn(), 
                    new CheckIn(), 
                    new CheckIn()
                }
            };

            // Act
            var isFull = evt.IsFull();

            // Assert
            Assert.IsTrue(isFull);
        }

        [TestMethod]
        public void Event_IsFull_ReturnsFalseWhenCheckInsBelowMaxCapacity()
        {
            // Arrange
            var evt = new Event 
            { 
                MaxCapacity = 5,
                CheckIns = new List<CheckIn>
                {
                    new CheckIn(), 
                    new CheckIn(), 
                    new CheckIn()
                }
            };

            // Act
            var isFull = evt.IsFull();

            // Assert
            Assert.IsFalse(isFull);
        }

        [TestMethod]
        public void Event_IsOverlapping_DetectsTimeConflicts()
        {
            // Arrange
            var existingEvent = new Event 
            { 
                StartTime = new DateTime(2024, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2024, 1, 1, 12, 0, 0)
            };

            // Act & Assert
            Assert.IsTrue(existingEvent.IsOverlapping(
                new DateTime(2024, 1, 1, 9, 0, 0), 
                new DateTime(2024, 1, 1, 11, 0, 0)
            ));

            Assert.IsTrue(existingEvent.IsOverlapping(
                new DateTime(2024, 1, 1, 11, 0, 0), 
                new DateTime(2024, 1, 1, 13, 0, 0)
            ));

            Assert.IsFalse(existingEvent.IsOverlapping(
                new DateTime(2024, 1, 1, 13, 0, 0), 
                new DateTime(2024, 1, 1, 14, 0, 0)
            ));
        }
    }
}