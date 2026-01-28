using Moq;
using Scheduler.Models;
using Scheduler.Data;
using Scheduler.Services;
using Microsoft.EntityFrameworkCore;


namespace SchedulerTest
{
    [TestClass]
    public class EventServiceTests
    {
        private Mock<SchedulerContext> _mockContext;
        private Mock<DbSet<Event>> _mockEventsSet;
        private Room _testRoom;
        private Staff _testOrganizer;
        private DateTime _validStartTime;
        private DateTime _validEndTime;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockContext = new Mock<SchedulerContext>();
            _mockEventsSet = new Mock<DbSet<Event>>();
            _mockContext.Setup(c => c.Events).Returns(_mockEventsSet.Object);

            _testRoom = new Office { RoomId = 1, Capacity = 50 };
            _testOrganizer = new Staff { UserId = 1 };
            _validStartTime = DateTime.Now.AddDays(1);
            _validEndTime = _validStartTime.AddHours(2);
        }

        [TestMethod]
        public void CreateEvent() // Test event created
        {

            var events = new List<Event>();
            _mockEventsSet.Setup(e => e.Add(It.IsAny<Event>()))
                .Callback<Event>(events.Add);
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);

            EventService.CreateEvent(
                "Test Event",
                _validStartTime,
                _validEndTime,
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
            _mockEventsSet.Verify(e => e.Add(It.Is<Event>(x =>
                x.Title == "Test Event" &&
                x.RoomId == _testRoom.RoomId &&
                x.OrganizerId == _testOrganizer.UserId)), Times.Once());
            _mockContext.Verify(c => c.SaveChanges(), Times.Once());
            Assert.AreEqual(1, events.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_NoTitle()
        {
            EventService.CreateEvent(
                "",
                _validStartTime,
                _validEndTime,
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_NullLocation()
        {
            EventService.CreateEvent(
                "Test Event",
                _validStartTime,
                _validEndTime,
                null,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_NullOrganizer()
        {
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validEndTime,
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                null);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_EndTimeBeforeStartTime()
        {
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validStartTime.AddHours(-1), 
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_PastStartTime()
        {
            EventService.CreateEvent(
                "test",
                DateTime.Now.AddHours(-1),
                DateTime.Now.AddHours(1),
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_TooShortDuration()
        {
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validStartTime.AddMinutes(14),
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_TooLongDuration()
        {
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validStartTime.AddHours(13),
                _testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateEvent_InvalidDepartment_ThrowsArgumentException()
        {
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validEndTime,
                _testRoom,
                EventCategory.Training,
                (Department)999,
                _mockContext.Object,
                _testOrganizer);
        }

        [TestMethod]
        public void CreateEvent_SetsMaxCapacityFromRoom()
        {
            var testRoom = new Office { RoomId = 1, Capacity = 100 };
            var events = new List<Event>();
            _mockEventsSet.Setup(e => e.Add(It.IsAny<Event>()))
                .Callback<Event>(events.Add);
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            EventService.CreateEvent(
                "test",
                _validStartTime,
                _validEndTime,
                testRoom,
                EventCategory.Training,
                Department.IT,
                _mockContext.Object,
                _testOrganizer);
            Assert.AreEqual(testRoom.Capacity, events[0].MaxCapacity);
        }
        [TestMethod]
        public void FilterEventsByCategory_WithMockedDbContext_ReturnsFilteredEvents()
        {
            var events = new List<Event>
            {
                new Event 
                { 
                    EventId = 1, 
                    Title = "Workshop 1", 
                    Category = EventCategory.Workshop
                },
                new Event 
                { 
                    EventId = 2, 
                    Title = "Seminar 1", 
                    Category = EventCategory.Seminar
                },
                new Event 
                { 
                    EventId = 3, 
                    Title = "Workshop 2", 
                    Category = EventCategory.Workshop
                },
                new Event 
                { 
                    EventId = 4, 
                    Title = "Training 1", 
                    Category = EventCategory.Training
                }
            };

            var eventsQueryable = events.AsQueryable();
            var mockEventsDbSet = new Mock<DbSet<Event>>();
            mockEventsDbSet.As<IQueryable<Event>>().Setup(m => m.Provider).Returns(eventsQueryable.Provider);
            mockEventsDbSet.As<IQueryable<Event>>().Setup(m => m.Expression).Returns(eventsQueryable.Expression);
            mockEventsDbSet.As<IQueryable<Event>>().Setup(m => m.ElementType).Returns(eventsQueryable.ElementType);
            mockEventsDbSet.As<IQueryable<Event>>().Setup(m => m.GetEnumerator()).Returns(() => eventsQueryable.GetEnumerator());
            
            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Events).Returns(mockEventsDbSet.Object);
            var filteredEvents = EventService.FilterEventsByCategory(EventCategory.Workshop, mockContext.Object);
            Assert.AreEqual(2, filteredEvents.Count, "Should return exactly 2 Workshop events");
            Assert.IsTrue(filteredEvents.All(e => e.Category == EventCategory.Workshop), 
                "All returned events should be Workshops");
            Assert.IsTrue(filteredEvents.Any(e => e.Title == "Workshop 1"), 
                "Should include 'Workshop 1'");
            Assert.IsTrue(filteredEvents.Any(e => e.Title == "Workshop 2"), 
                "Should include 'Workshop 2'");
        }


        
    }
}