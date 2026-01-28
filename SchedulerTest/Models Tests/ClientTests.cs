using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class ClientModelTests
    {
        [TestMethod]
        public void Client_DefaultConstructor_InitializesEmptyProperties()
        {
            // Arrange
            var client = new Client();

            // Assert
            Assert.IsNull(client.PreferredEventCategory);
            Assert.AreEqual(0, client.ClientId);
        }

        [TestMethod]
        public void Client_SetPreferredEventCategory_CategorySet()
        {
            // Arrange
            var client = new Client 
            { 
                PreferredEventCategory = EventCategory.Workshop 
            };

            // Assert
            Assert.AreEqual(EventCategory.Workshop, client.PreferredEventCategory);
        }

        [TestMethod]
        public void Client_InheritanceFromUser_PropertiesInherited()
        {
            // Arrange
            var client = new Client 
            { 
                UserId = 1,
                Name = "Test Client",
                Email = "test@example.com",
                UserName = "testuser"
            };

            // Assert
            Assert.AreEqual(1, client.UserId);
            Assert.AreEqual("Test Client", client.Name);
            Assert.AreEqual("test@example.com", client.Email);
            Assert.AreEqual("testuser", client.UserName);
        }
    }
}