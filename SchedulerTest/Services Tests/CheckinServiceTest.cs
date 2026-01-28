using System;
using System.Linq;
using Moq; 
using Microsoft.EntityFrameworkCore;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;

namespace SchedulerTest
{
    [TestClass]
    public class CheckInServiceTests
    {
        //Test add checkin
        [TestMethod]
        public void AddCheckIn_WithMockedDbContext_SavesToDatabase()
        {
    
            var user = new Client
            {
                UserId = 1,
                Name = "Test Vini",
                UserName = "testvini"
            };

            var evt = new Event
            {
                EventId = 1,
                Title = "Test Vini Event",
                StartTime = DateTime.Now.AddDays(1),
                EndTime = DateTime.Now.AddDays(1).AddHours(2)
            };
            var checkIns = new List<CheckIn>();
            var mockCheckInsDbSet = new Mock<DbSet<CheckIn>>();
            
            mockCheckInsDbSet.Setup(d => d.Add(It.IsAny<CheckIn>())).Callback<CheckIn>(checkIn => 
            {
                checkIns.Add(checkIn);
            });
            
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.CheckIns).Returns(mockCheckInsDbSet.Object);
            mockContext.Setup(c => c.SaveChanges()).Returns(1); 
            CheckInService.AddCheckIn(evt, user, mockContext.Object);
            mockContext.Verify(c => c.CheckIns.Add(It.IsAny<CheckIn>()), Times.Once);
            mockContext.Verify(c => c.SaveChanges(), Times.Once);
            
            Assert.AreEqual(1, checkIns.Count, "One check-in should have been added");
            Assert.AreEqual(user.UserId, checkIns[0].UserId, "Check-in should have the correct user ID");
            Assert.AreEqual(evt.EventId, checkIns[0].EventId, "Check-in should have the correct event ID");
            Assert.AreEqual(user, checkIns[0].User, "Check-in should reference the user object");
            Assert.AreEqual(evt, checkIns[0].Event, "Check-in should reference the event object");
            Assert.IsTrue(checkIns[0].CheckInTime <= DateTime.Now, "Check-in time should be current or past");
        }

    }
}