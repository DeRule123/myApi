using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using NUnit.Framework;
using myAPI.Data;
using myAPI.Data.Entity;
using myAPI.API;
using System.Collections.Generic;
namespace myAPI.Tests
{
    [TestFixture]
    public class ToDoControllerTests
    {
        private DataContext _testContext;
        private ToDoController _controller;

        [SetUp]
        public void SetUp()
        {
            var databaseName = "TestDatabase_" + Guid.NewGuid().ToString("N");
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            _testContext = new DataContext(options);
            _controller = new ToDoController(_testContext);
        }

        [TearDown]
        public void TearDown()
        {
            _testContext?.Dispose();
        }

        [Test]
        public void Test_GetAllToDos_WhenCalled_ReturnsACollection()
        {
            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
        }

        [Test]
        public void Test_GetAllToDos_WhenDBempty_ReturnsEmptyCollection()
        {
            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllToDos_WhenCalled_ReturnsAllToDos()
        {
            // Arrange
            var testToDos = new List<ToDo>
            {
                new ToDo { Item = "First task", Completed = false },
                new ToDo { Item = "Second task", Completed = false }
            };
            _testContext.ToDos.AddRange(testToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value, Is.EquivalentTo(testToDos));
        }
    }
}