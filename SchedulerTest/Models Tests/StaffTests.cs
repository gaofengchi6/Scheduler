using System;
using System.Collections.Generic;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class StaffModelTests
    {
        [TestMethod]
        public void Staff_DefaultConstructor_InitializesEmptyManagedEvents()
        {
            // Arrange
            var staff = new Staff();

            // Assert
            Assert.IsNotNull(staff.ManagedEvents);
            Assert.AreEqual(0, staff.ManagedEvents.Count);
        }

        [TestMethod]
        public void Staff_AddManagedEvent_EventAddedToList()
        {
            // Arrange
            var staff = new Staff();
            var evt = new Event 
            { 
                EventId = 1, 
                Title = "Test Event" 
            };

            // Act
            staff.ManagedEvents.Add(evt);

            // Assert
            Assert.AreEqual(1, staff.ManagedEvents.Count);
            Assert.IsTrue(staff.ManagedEvents.Contains(evt));
        }

        [TestMethod]
        public void Staff_InheritanceFromUser_PropertiesInherited()
        {
            // Arrange
            var staff = new Staff 
            { 
                UserId = 1,
                Name = "Test Staff",
                Email = "staff@example.com",
                UserName = "staffuser",
                Department = Department.IT
            };

            // Assert
            Assert.AreEqual(1, staff.UserId);
            Assert.AreEqual("Test Staff", staff.Name);
            Assert.AreEqual("staff@example.com", staff.Email);
            Assert.AreEqual("staffuser", staff.UserName);
            Assert.AreEqual(Department.IT, staff.Department);
        }
    }
}