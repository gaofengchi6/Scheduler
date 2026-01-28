using System;
using System.Collections.Generic;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class CheckInModelTests
    {

        [TestMethod]
        public void CheckIn_StringRepresentation_MatchesExpectedFormat()
        {
            // Arrange
            var checkIn = new CheckIn 
            { 
                CheckInId = 1, 
                UserId = 100, 
                EventId = 200, 
                CheckInTime = new DateTime(2024, 5, 10, 14, 30, 0)
            };

            // Act
            var stringRepresentation = checkIn.ToString();

            // Debug: Print out the exact string
            Console.WriteLine($"Actual string: '{stringRepresentation}'");

            // Assert
            Assert.IsTrue(
                stringRepresentation == $"CheckIn ID: 1, User: 100, Event: 200, Time: {checkIn.CheckInTime}"
            );
        }
    }
}