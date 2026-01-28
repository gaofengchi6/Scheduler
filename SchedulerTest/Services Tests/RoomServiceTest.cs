using Microsoft.EntityFrameworkCore;
using Moq;
using Scheduler.Data;
using Scheduler.Models;
using Scheduler.Services;

namespace Scheduler.Tests.Services
{
    [TestClass]
    public class RoomServiceTests
    {
        private Mock<SchedulerContext> _mockContext;
        private Mock<DbSet<Room>> _mockRoomsSet;
        private List<Room> _mockRoomData;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockContext = new Mock<SchedulerContext>();
            _mockRoomsSet = new Mock<DbSet<Room>>();
            _mockRoomData = new List<Room>();
            _mockRoomsSet.As<IQueryable<Room>>()
                .Setup(m => m.Provider).Returns(_mockRoomData.AsQueryable().Provider);
            _mockRoomsSet.As<IQueryable<Room>>()
                .Setup(m => m.Expression).Returns(_mockRoomData.AsQueryable().Expression);
            _mockRoomsSet.As<IQueryable<Room>>()
                .Setup(m => m.ElementType).Returns(_mockRoomData.AsQueryable().ElementType);
            _mockRoomsSet.As<IQueryable<Room>>()
                .Setup(m => m.GetEnumerator()).Returns(_mockRoomData.AsQueryable().GetEnumerator());

            _mockContext.Setup(c => c.Rooms).Returns(_mockRoomsSet.Object);
        }

        [TestMethod] // Test if adding room with unique name, should success
        public void AddRoom_UniqueName_AddsAndReturnsRoom()
        {
            var newRoom = new Office { Name = "New Room", Capacity = 20 };
            _mockRoomsSet.Setup(m => m.Add(It.IsAny<Room>()))
                .Callback<Room>(r => _mockRoomData.Add(r));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            var result = RoomService.AddRoom(newRoom, _mockContext.Object);
            Assert.AreEqual(newRoom.Name, result.Name);
            _mockRoomsSet.Verify(m => m.Add(newRoom), Times.Once);
            _mockContext.Verify(m => m.SaveChanges(), Times.Once);
            Assert.AreEqual(1, _mockRoomData.Count);
        }

        [TestMethod] // Test if adding room with non unique name, should throw exception
        [ExpectedException(typeof(InvalidOperationException))]
        public void AddRoom_DuplicateName_ThrowsException()
        {
            var existingRoom = new Office { Name = "room", Capacity = 20 };
            _mockRoomData.Add(existingRoom);
            var duplicateRoom = new Office { Name = "room", Capacity = 30 };
            RoomService.AddRoom(duplicateRoom, _mockContext.Object);
        }

        [TestMethod] // room availability with available timeslot
        public void IsRoomAvailable_AvailableTimeSlot()
        {
            var room = new Office 
            { 
                RoomId = 1,
                ReservedTimeSlots = new List<TimeSlot>()
            };
            _mockRoomData.Add(room);
            var result = RoomService.IsRoomAvailable(1, DateTime.Now.AddHours(1), DateTime.Now.AddHours(2), _mockContext.Object);
            Assert.IsTrue(result);
        }

        [TestMethod] // room availability with conflicting timeslot
        public void IsRoomAvailable_ConflictingTimeSlot()
        {
            var room = new Office
            { 
                RoomId = 1,
                ReservedTimeSlots = new List<TimeSlot>
                {
                    new TimeSlot(DateTime.Now.AddHours(1), DateTime.Now.AddHours(2))
                }
            };
            _mockRoomData.Add(room);
            var result = RoomService.IsRoomAvailable(1, DateTime.Now.AddHours(1.5), DateTime.Now.AddHours(2.5), _mockContext.Object);
            Assert.IsFalse(result);
        }

        [TestMethod] 
        [ExpectedException(typeof(KeyNotFoundException))]  // testing room IsRoomAvailable with invalid roomId input
        public void IsRoomAvailable_InvalidRoomId()
        {
            RoomService.IsRoomAvailable(10000, DateTime.Now, DateTime.Now.AddHours(1), _mockContext.Object);
        }

        [TestMethod] // Test reserveroom with available timeslot
        public void ReserveRoom_AvailableTimeSlot()
        {
            var room = new Office 
            { 
                RoomId = 1,
                ReservedTimeSlots = new List<TimeSlot>()
            };
            _mockRoomData.Add(room);
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            var timeSlot = new TimeSlot(DateTime.Now.AddHours(1), DateTime.Now.AddHours(2));
            var result = RoomService.ReserveRoom(1, timeSlot, _mockContext.Object);
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, room.ReservedTimeSlots.Count);
            _mockContext.Verify(c => c.SaveChanges(), Times.Once);
        }

        [TestMethod] // Test reserveroom with unavailable timeslot
        public void ReserveRoom_ConflictingTimeSlot()
        {
            var room = new Office 
            { 
                RoomId = 1,
                ReservedTimeSlots = new List<TimeSlot>
                {
                    new TimeSlot(DateTime.Now.AddHours(1), DateTime.Now.AddHours(2))
                }
            };
            _mockRoomData.Add(room);
            var conflictingSlot = new TimeSlot(DateTime.Now.AddHours(1.5), DateTime.Now.AddHours(2.5));
            var result = RoomService.ReserveRoom(1, conflictingSlot, _mockContext.Object);
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Room is not available during the requested timeslot.", result.Message);
        }
        [TestMethod]
        public void ReserveRoom_IvalidRoom() // Test reserving a room that does not exist
        {
            var result = RoomService.ReserveRoom(1000, new TimeSlot(DateTime.Now, DateTime.Now.AddHours(1)), _mockContext.Object);
            Assert.IsFalse(result.Success);
            Assert.AreEqual("no such room", result.Message);
        }

        [TestMethod]
        public void GetRequiredRoomByName() 
        {
            var room = new Office { Name = "test" };
            _mockRoomData.Add(room);
            var result = RoomService.GetRequiredRoomByName("test", _mockContext.Object);
            Assert.IsNotNull(result);
            Assert.AreEqual("test", result.Name);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void GetRequiredRoomByName_InvalidRoom()
        {
            RoomService.GetRequiredRoomByName("none", _mockContext.Object);
        }

    }
}