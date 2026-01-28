using System;
using System.Collections.Generic;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class UserModelTests
    {
        [TestMethod]
        public void User_SetPassword_HashedPasswordCreated()
        {
            // Arrange
            var user = new Client();
            string plainPassword = "testpassword";

            // Act
            user.SetPassword(plainPassword);

            // Assert
            Assert.IsNotNull(user.HashedPassword);
            Assert.AreNotEqual(plainPassword, user.HashedPassword);
        }

        [TestMethod]
        public void User_VerifyPassword_CorrectPasswordReturnsTrue()
        {
            // Arrange
            var user = new Client();
            string plainPassword = "testpassword";
            user.SetPassword(plainPassword);

            // Act
            var verificationResult = user.VerifyPassword(plainPassword);

            // Assert
            Assert.IsTrue(verificationResult);
        }

        [TestMethod]
        public void User_IsAvailable_ReturnsFalseWhenTimeSlotConflicts()
        {
            // Arrange
            var user = new Client();
            var existingTimeSlot = new TimeSlot(
                DateTime.Now.AddHours(1), 
                DateTime.Now.AddHours(3)
            );
            user.ReservedTimeSlots.Add(existingTimeSlot);

            var conflictingTimeSlot = new TimeSlot(
                DateTime.Now.AddHours(2), 
                DateTime.Now.AddHours(4)
            );

            // Act
            var isAvailable = user.IsAvailable(conflictingTimeSlot.Start, conflictingTimeSlot.End);

            // Assert
            Assert.IsFalse(isAvailable);
        }
        [TestMethod]
        public void User_VerifyPassword_WrongPasswordReturnsFalse()
        {
            // Arrange
            var user = new Client();
            string correctPassword = "testpassword";
            user.SetPassword(correctPassword);

            // Act
            var verificationResult = user.VerifyPassword("wrongpassword");

            // Assert
            Assert.IsFalse(verificationResult);
        }

        [TestMethod]
        public void User_IsAvailable_ReturnsTrueWhenNoTimeSlotConflicts()
        {
            // Arrange
            var user = new Client();
            var existingTimeSlot = new TimeSlot(
                DateTime.Now.AddHours(1), 
                DateTime.Now.AddHours(3)
            );
            user.ReservedTimeSlots.Add(existingTimeSlot);

            var nonConflictingTimeSlot = new TimeSlot(
                DateTime.Now.AddHours(4), 
                DateTime.Now.AddHours(5)
            );

            // Act
            var isAvailable = user.IsAvailable(nonConflictingTimeSlot.Start, nonConflictingTimeSlot.End);

            // Assert
            Assert.IsTrue(isAvailable);
        }
    }
}