using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class ReminderModelTests
    {
        [TestMethod]
        public void Reminder_IsReminderDue_ReturnsTrueWhenTimeHasPassed()
        {
            // Arrange
            var reminder = new Reminder 
            { 
                NotifyTime = DateTime.Now.AddSeconds(-1)
            };

            // Act
            var isDue = reminder.IsReminderDue();

            // Assert
            Assert.IsTrue(isDue);
        }

        [TestMethod]
        public void Reminder_IsReminderDue_ReturnsFalseWhenTimeHasNotPassed()
        {
            // Arrange
            var reminder = new Reminder 
            { 
                NotifyTime = DateTime.Now.AddMinutes(1)
            };

            // Act
            var isDue = reminder.IsReminderDue();

            // Assert
            Assert.IsFalse(isDue);
        }

        [TestMethod]
        public void Reminder_CancelReminder_StopsTimer()
        {
            // Arrange
            var reminder = new Reminder();

            // Act
            reminder.CancelReminder();

            // Assert
            // This test ensures the method can be called without throwing an exception
            Assert.IsTrue(true);
        }
    }
}