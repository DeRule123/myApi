using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using NUnit.Framework;
using myAPI.Data;
using myAPI.Data.Entity;
using myAPI.API;
using System.Collections.Generic;
using Moq;
using System.Net.Http;
using System.Net.Http.Json;
namespace myAPI.Tests
{
    [TestFixture]
    public class ToDoControllerTests
    {
        private DataContext _testContext;
        private ToDoController _controller;
        private ApiFactory _factory = null;
        private HttpClient _client = null;

        [SetUp]
        public void SetUp()
        {
            var databaseName = "TestDatabase_" + Guid.NewGuid().ToString("N");
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            _testContext = new DataContext(options);
            _controller = new ToDoController(_testContext);

            _factory = new ApiFactory();
            _client = _factory.CreateClient();
        }

        [TearDown]
        public void TearDown()
        {
            _testContext?.Dispose();
            _client?.Dispose();
            _factory?.Dispose();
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
            // Act
            var response = _client.PostAsJsonAsync("/home/todo/add", new { }).Result;

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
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

        [Test]
        public void Test_MarkToDoAsCompleted_WhenCalledWhenEmptyDB_ReturnsNotfound()
        {
            // Act
            var result = _controller.MarkToDoAsCompleted(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_MarkToDoAsCompleted_WhenCalledWithExistingToDo_Returns200()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = false };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.MarkToDoAsCompleted(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_MarkToDoAsCompleted_WhenCalledWithCompletedToDo_Returns417()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = true };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.MarkToDoAsCompleted(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(417));
        }

        [Test]
        public void Test_MarkToDoAsCompleted_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new ToDoController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.MarkToDoAsCompleted(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_MarkToDoAsNotompleted_WhenCalledWithExistingToDo_Returns200()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = true };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.MarkToDoAsUncomplete(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_MarkToDoAsNotCompleted_WhenCalledWithNotCompletedToDo_Returns417()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = false };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.MarkToDoAsUncomplete(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(417));
        }

        [Test]
        public void Test_MarkToDoAsNotCompleted_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new ToDoController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.MarkToDoAsUncomplete(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_DeleteToDo_WhenDMempty_ReturnsNotFound()
        {
            // Act
            var result = _controller.DeleteToDo(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_DeleteToDo_WhenCalledWithExistingToDo_Returns200()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = false };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.DeleteToDo(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteToDo_WhenCalledWithCompletedToDo_Returns200()
        {
            // Arrange
            var existingToDo = new ToDo { Item = "Existing task", Completed = true };
            _testContext.ToDos.Add(existingToDo);
            _testContext.SaveChanges();

            // Act
            var result = _controller.DeleteToDo(existingToDo.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteToDo_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new ToDoController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.DeleteToDo(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_DeleteAll_WhenDBempty_ReturnsStatusCode500()
        {
            // Act
            var result = _controller.DeleteAllCompleted().Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_DeleteAll_WhenCalledWithCompletedToDos_Returns200()
        {
            // Arrange
            var completedToDos = new List<ToDo>
            {
                new ToDo { Item = "Completed task 1", Completed = true },
                new ToDo { Item = "Completed task 2", Completed = true }
            };
            _testContext.ToDos.AddRange(completedToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.DeleteAllCompleted().Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteAll_WhenNotAllCompleted_OnlyDeletesCompletedToDos()
        {
            // Arrange
            var mixedToDos = new List<ToDo>
            {
                new ToDo { Item = "Completed task", Completed = true },
                new ToDo { Item = "Remaining task", Completed = false }
            };
            _testContext.ToDos.AddRange(mixedToDos);
            _testContext.SaveChanges();

            // Act
            var result = _controller.DeleteAllCompleted().Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());

            var remainingToDos = _testContext.ToDos.ToList();
            Assert.That(remainingToDos, Has.Exactly(1).Items);
            Assert.That(remainingToDos[0].Item, Is.EqualTo("Remaining task"));
        }

        [Test]
        public void Test_DeleteAll_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new ToDoController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.DeleteAllCompleted().Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult?.StatusCode, Is.EqualTo(500));
        }
    }
}
