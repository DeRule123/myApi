using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using NUnit.Framework;
using myAPI.Data;
using myAPI.Data.Entity;
using myAPI.API;
using Moq;
using System.Net.Http;
using System.Net.Http.Json;
namespace myAPI.Tests
{
    [TestFixture]
    public class WorkoutRoutineControllerTests
    {
        private DataContext _context;
        private WorkoutRoutineController _controller;

        private ApiFactory _factory = null;
        private HttpClient _client = null;

        [SetUp]
        public void Setup()
        {
            var databaseName = "TestDatabase_" + Guid.NewGuid().ToString("N");
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            _context = new DataContext(options);
            _controller = new WorkoutRoutineController(_context);

            _factory = new ApiFactory();
            _client = _factory.CreateClient();
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
            _client?.Dispose();
            _factory?.Dispose();
        }

        [Test]
        public void Test_GetAll_NoRoutines_ReturnsNotFound()
        {

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_GetAll_WithRoutines_ReturnsRoutines()
        {
            // Arrange
            var routine1 = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            var routine2 = new WorkoutRoutine { Day = "Tuesday", WorkoutId = 2 };
            _context.WorkoutRoutines.Add(routine1);
            _context.WorkoutRoutines.Add(routine2);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(2));
        }

        [Test]
        public void Test_GetAll_Exception_ReturnsInternalServerError()
        {
            // Arrange
            _context.Dispose(); // Dispose the context to simulate an exception

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.TypeOf<ObjectResult>());
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_GetWorkoutIdForDay_NoRoutine_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetWorkoutIdForDay("Monday").Result;

            // Assert
            Assert.That(result, Is.TypeOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_GetWorkoutIdForDay_WithRoutine_ReturnsWorkoutId()
        {
            // Arrange
            var routine = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            _context.WorkoutRoutines.Add(routine);
            _context.SaveChanges();

            // Act
            var result = _controller.GetWorkoutIdForDay("Monday").Result;

            // Assert
            Assert.That(result, Is.TypeOf<OkObjectResult>());
            var okResult = result as OkObjectResult;
            Assert.That(okResult.Value.ToString(), Does.Contain("Workout id for day Monday is 1"));
        }

        [Test]
        public void Test_GetWorkoutIdForDay_Exception_ReturnsInternalServerError()
        {
            // Arrange
            _context.Dispose(); // Dispose the context to simulate an exception

            // Act
            var result = _controller.GetWorkoutIdForDay("Monday").Result;

            // Assert
            Assert.That(result, Is.TypeOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }
    }
}