using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Moq;
using Scheduler.Data;
using Scheduler.Models;
using Scheduler.Services;

namespace Scheduler.Tests.Services
{
    [TestClass]
    public class UserServiceTests
    {
        private Mock<SchedulerContext> _mockContext;
        private Mock<DbSet<User>> _mockUsersSet;
        private List<User> _mockUserData;

        [TestInitialize]
        public void TestInitialize()
        {
            _mockContext = new Mock<SchedulerContext>();
            _mockUsersSet = new Mock<DbSet<User>>();
            _mockUserData = new List<User>();
            _mockUsersSet.As<IQueryable<User>>()
                .Setup(m => m.Provider).Returns(_mockUserData.AsQueryable().Provider);
            _mockUsersSet.As<IQueryable<User>>()
                .Setup(m => m.Expression).Returns(_mockUserData.AsQueryable().Expression);
            _mockUsersSet.As<IQueryable<User>>()
                .Setup(m => m.ElementType).Returns(_mockUserData.AsQueryable().ElementType);
            _mockUsersSet.As<IQueryable<User>>()
                .Setup(m => m.GetEnumerator()).Returns(_mockUserData.AsQueryable().GetEnumerator());

            _mockContext.Setup(c => c.Users).Returns(_mockUsersSet.Object);
        }


        [TestMethod]
        public void GetUserById_InvalidId() // Get user with invalid id, should get null
        {
            var result = UserService.GetUserById(1000, _mockContext.Object);
            Assert.IsNull(result);
        }



        [TestMethod]
        public void GetUserByUsername_InvalidUsername()  // Get user with invalid username, should get null
        {
            var result = UserService.GetUserByUsername("none", _mockContext.Object);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void AddUser_ValidUser() // Test adding valid user, should be added
        {
            var newUser = new Staff { UserId = 1 };
            _mockUsersSet.Setup(m => m.Add(It.IsAny<User>()))
                .Callback<User>(u => _mockUserData.Add(u));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            UserService.AddUser(newUser, _mockContext.Object);
            _mockUsersSet.Verify(m => m.Add(newUser), Times.Once);
            _mockContext.Verify(c => c.SaveChanges(), Times.Once);
            Assert.AreEqual(1, _mockUserData.Count);
        }

        [TestMethod] // Test adding valid user, should throw exception
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddUser_InvalidUser()
        {
            UserService.AddUser(null, _mockContext.Object);
        }

        [TestMethod] // Delete a valid user
        public void DeleteUser_ValidUser()
        {
            var user = new Staff { UserId = 1 };
            _mockUserData.Add(user);
            _mockUsersSet.Setup(m => m.Remove(It.IsAny<User>()))
                .Callback<User>(u => _mockUserData.Remove(u));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            UserService.DeleteUser(user, _mockContext.Object);
            _mockUsersSet.Verify(m => m.Remove(user), Times.Once);
            _mockContext.Verify(c => c.SaveChanges(), Times.Once);
            Assert.AreEqual(0, _mockUserData.Count);
        }

        [TestMethod] // Delete a user that does not exist
        [ExpectedException(typeof(ArgumentNullException))]
        public void DeleteUser_InvalidUser()
        {
            UserService.DeleteUser(null, _mockContext.Object);
        }



        [TestMethod]
        public void AuthenticateUser_InvalidPassword() 
        {
            var user = new Staff { UserId = 1, UserName = "testuser" };
            user.SetPassword("correct");
            _mockUserData.Add(user);
            var result = UserService.AuthenticateUser("testuser", "wrong", "client", _mockContext.Object);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void RegisterStaff_Success()
        {
            _mockUsersSet.Setup(m => m.Add(It.IsAny<Staff>()))
                .Callback<User>(u => _mockUserData.Add(u));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            var result = UserService.RegisterStaff(
                "flash",
                "flash",
                "flash@gmail.com",
                Department.IT,
                "password",
                _mockContext.Object);
            Assert.IsTrue(result.StartsWith("Registration Successful!"));
            Assert.AreEqual(1, _mockUserData.Count);
            var staff = _mockUserData[0] as Staff;
            Assert.IsNotNull(staff);
            Assert.AreEqual("Staff", staff.Role);
        }

        [TestMethod]
        public void RegisterClient_Success()
        {
            _mockUsersSet.Setup(m => m.Add(It.IsAny<Client>()))
                .Callback<User>(u => _mockUserData.Add(u));
            _mockContext.Setup(c => c.SaveChanges()).Returns(1);
            var result = UserService.RegisterClient(
                "joe",
                "joe",
                "joe@gmail.com",
                EventCategory.Training,
                "password",
                _mockContext.Object);
            Assert.IsTrue(result.StartsWith("Registration Successful!"));
            Assert.AreEqual(1, _mockUserData.Count);
            var client = _mockUserData[0] as Client;
            Assert.IsNotNull(client);
            Assert.AreEqual("Client", client.Role);
        }
        [TestMethod]
        public void GetUserById_UserExists()
        {
            var user = new Client 
            { 
                UserId = 1, 
                Name = "Test Vini", 
                UserName = "testvini",
                Email = "vini@example.com",
                CheckIns = new List<CheckIn>(),
                Reminders = new List<Reminder>()
            };

            var users = new List<User> { user };
            var usersQueryable = users.AsQueryable();

            var mockUsersDbSet = new Mock<DbSet<User>>();
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.Provider).Returns(usersQueryable.Provider);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.Expression).Returns(usersQueryable.Expression);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.ElementType).Returns(usersQueryable.ElementType);
            mockUsersDbSet.As<IQueryable<User>>().Setup(m => m.GetEnumerator()).Returns(() => usersQueryable.GetEnumerator());

            var mockContext = new Mock<SchedulerContext>();
            mockContext.Setup(c => c.Users).Returns(mockUsersDbSet.Object);
            var result = UserService.GetUserById(1, mockContext.Object);
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.UserId);
            Assert.AreEqual("Test Vini", result.Name);
            Assert.AreEqual("testvini", result.UserName);
        }
    }
}