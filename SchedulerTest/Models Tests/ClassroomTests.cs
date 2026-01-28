using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class ClassroomModelTests
    {
        [TestMethod]
        public void Classroom_ReserveMethod_ReturnsCorrectString()
        {
            // Arrange
            var classroom = new Classroom 
            { 
                RoomId = 1, 
                Name = "Test Classroom", 
                Capacity = 30,
                IsLab = false 
            };

            // Act
            var reserveResult = classroom.Reserve();

            // Assert
            Assert.AreEqual("Classroom: Test Classroom (Capacity: 30, ID: 1). reserved!", reserveResult);
        }

        [TestMethod]
        public void Classroom_LabClassroom_ToStringShowsLabType()
        {
            // Arrange
            var labClassroom = new Classroom 
            { 
                RoomId = 2, 
                Name = "Lab Classroom", 
                Capacity = 20,
                IsLab = true 
            };

            // Act
            var stringRepresentation = labClassroom.ToString();

            // Assert
            Assert.AreEqual("Lab: Lab Classroom (Capacity: 20, ID: 2).", stringRepresentation);
        }

        [TestMethod]
        public void Classroom_NonLabClassroom_ToStringShowsClassroomType()
        {
            // Arrange
            var classroom = new Classroom 
            { 
                RoomId = 3, 
                Name = "Regular Classroom", 
                Capacity = 25,
                IsLab = false 
            };

            // Act
            var stringRepresentation = classroom.ToString();

            // Assert
            Assert.AreEqual("Classroom: Regular Classroom (Capacity: 25, ID: 3).", stringRepresentation);
        }
    }
}