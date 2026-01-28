using System;
using Scheduler.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace SchedulerTest
{
    [TestClass]
    public class OfficeModelTests
    {

        [TestMethod]
        public void Office_DepartmentProperty_CanBeSet()
        {
            // Arrange
            var office = new Office();

            // Act
            office.Department = Department.Admission;

            // Assert
            Assert.AreEqual(Department.Admission, office.Department);
        }
    }
}