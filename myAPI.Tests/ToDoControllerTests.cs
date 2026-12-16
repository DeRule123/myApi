using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using NUnit.Framework;
using myAPI.Data;
using myAPI.Data.Entity;
using myAPI.API;
using System.Collections.Generic;
using Moq;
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

        [Test]
        public void Test_GetAllRemainingToDos_WhenAllCOmpleted_ReturnsEmptyCollection()
        {
            // Arrange
            var testToDos = new List<ToDo>
            {
                new ToDo { Item = "First task", Completed = true },
                new ToDo { Item = "Second task", Completed = true }
            };
            _testContext.ToDos.AddRange(testToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAllRemaining().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllRemainingToDos_WhenEmptyDb_ReturnsEmptyCollection()
        {
            // Act
            var result = _controller.GetAllRemaining().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllRemainingToDos_WhenCalled_ReturnsAllRemainingToDos()
        {
            // Arrange
            var testToDos = new List<ToDo>
            {
                new ToDo { Item = "First task", Completed = false },
                new ToDo { Item = "Second task", Completed = true },
                new ToDo { Item = "Third task", Completed = false }
            };
            _testContext.ToDos.AddRange(testToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAllRemaining().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Has.Exactly(2).Items);
            Assert.That(result.Value, Has.Exactly(1).Matches<ToDo>(t => t.Item == "First task"));
            Assert.That(result.Value, Has.Exactly(1).Matches<ToDo>(t => t.Item == "Third task"));
        }

        [Test]
        public void Test_GetAllCompletedToDos_WhenEmptyDb_ReturnsEmptyCollection()
        {
            // Act
            var result = _controller.GetAllCompleted().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllCompletedToDos_WhenAllRemaining_ReturnsEmptyCollection()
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
            var result = _controller.GetAllCompleted().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllCompletedToDos_WhenAllCompleted_ReturnsAllCompletedToDos()
        {
            // Arrange
            var testToDos = new List<ToDo>
            {
                new ToDo { Item = "First task", Completed = true },
                new ToDo { Item = "Second task", Completed = true }
            };
            _testContext.ToDos.AddRange(testToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAllCompleted().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Has.Exactly(2).Items);
        }

        [Test]
        public void Test_GetAllCompletedToDos_WhenOnlyOneCompleted_ReturnsOnlyCompletedToDos()
        {
            // Arrange
            var testToDos = new List<ToDo>
            {
                new ToDo { Item = "First task", Completed = true },
                new ToDo { Item = "Second task", Completed = false }
            };
            _testContext.ToDos.AddRange(testToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAllCompleted().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<ToDo>>());
            Assert.That(result.Value, Has.Exactly(1).Items);
            Assert.That(result.Value, Has.Exactly(1).Matches<ToDo>(t => t.Item == "First task"));
        }

        [Test]
        public void Test_CreateToDo_WhenCalledWithNewToDo_ReturnsCreatedResult()
        {
            // Arrange
            var newToDo = new ToDo { Item = "New task", Completed = false };

            // Act
            var result = _controller.CreateToDo(newToDo).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public void Test_CreateToDo_WhenCalledWithExistingToDo_Returns417StatusCode()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = false };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            var newToDoWithSameItem = new ToDo { Item = "Existing task", Completed = false };

            // Act
            var result = _controller.CreateToDo(newToDoWithSameItem).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(417));
        }

        [Test]
        public void Test_CreateToDo_WhenModelStateIsInvalid_ReturnsBadRequest()
        {
            // Arrange
            var invalidToDo = new ToDo { Item = "", Completed = false }; // Missing required Item property

            _controller.ModelState.AddModelError("Item", "The Item field is required.");

            // Act
            var result = _controller.CreateToDo(invalidToDo).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void Test_CreateToDo_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new ToDoController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            var toDo = new ToDo { Item = "Test Item" };

            // Act
            var result = controller.CreateToDo(toDo).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }
    }
}