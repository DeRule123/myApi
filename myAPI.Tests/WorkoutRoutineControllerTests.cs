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
using Microsoft.VisualBasic;
using System.Net.WebSockets;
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
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_AddNewWorkoutRoutine_ValidRoutine_ReturnsOk()
        {
            // Arrange
            var workoutRoutine = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };

            // Act
            var result = _controller.AddNewWorkoutRoutine(workoutRoutine).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public void Test_AddNewWorkoutRoutine_RoutineAlreadyExist_ReturnStatusCode417()
        {
            // Arrange
            var workoutRoutine = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            _context.WorkoutRoutines.Add(workoutRoutine);
            _context.SaveChanges();

            var duplicateRoutine = workoutRoutine;

            // Act
            var result = _controller.AddNewWorkoutRoutine(duplicateRoutine).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(417));

        }

        [Test]
        public void Test_AddNewWorkoutRoutine_ModelIsNotValid_ReturnsBadRequest()
        {
            // Act
            var response = _client.PostAsJsonAsync("/home/workoutRoutine/add", new {}).Result;

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }

        [Test]
        public void Test_AddNewWorkout_ExceptionThrown_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutRoutineController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            var workoutRoutine = new WorkoutRoutine{ Day = "Saturday", WorkoutId = 3 };

            // Act
            var result = controller.AddNewWorkoutRoutine(workoutRoutine).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_UpdateWorkoutRoutine_EntryNotInDB_ReturnsNotFound()
        {
            // Act
            var result = _controller.UpdateWorkoutRoutine("Tuesday", 1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_UpdateWorkoutRoutine_NotValidWorkout_ReturnsNotFound()
        {
            // Arrange
            var workout = new Workout { Variant = "Weights", Exercises = new List<string>{ "Pull ups", "push ups" } };
            _context.Workouts.Add(workout);
            _context.SaveChanges();

            var workoutRoutine = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            _context.WorkoutRoutines.Add(workoutRoutine);
            _context.SaveChanges();

            // Act
            var result = _controller.UpdateWorkoutRoutine(workoutRoutine.Day, workout.Id + 1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_UpdateWorkoutRoutine_ValidDayAndId_ReturnsOkObjectResult()
        {
            // Arrange
            var workout = new Workout { Variant = "Weights", Exercises = new List<string>{ "Pull ups", "push ups" } };
            _context.Workouts.Add(workout);
            _context.SaveChanges();

            var workoutRoutine = new WorkoutRoutine { Day = "Monday", WorkoutId = 2 };
            _context.WorkoutRoutines.Add(workoutRoutine);
            _context.SaveChanges();

            // Act
            var result = _controller.UpdateWorkoutRoutine(workoutRoutine.Day, workout.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_UpdateWorkoutRoutine_WhenExceptionOccurs_InternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutRoutineController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            var workoutRoutine = new WorkoutRoutine{ Day = "Saturday", WorkoutId = 3 };

            // Act
            var result = controller.UpdateWorkoutRoutine(workoutRoutine.Day, workoutRoutine.WorkoutId + 1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_ChangeDayOfWorkoutRoutine_WhenIdInvalid_ReturnsNotFound()
        {
            // Act
            var result = _controller.ChangeDayOfWorkoutRoutine(1, "Monday").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_ChangeDayOfWorkoutRoutine_WhenValidDayAndId_ReturnsOK()
        {
            // Arrange
            var workoutRoutine = new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            _context.WorkoutRoutines.Add(workoutRoutine);
            _context.SaveChanges();

            // Act
            var result = _controller.ChangeDayOfWorkoutRoutine(1, "Wednesday").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteWorkoutRoutine_NoRoutine_ReturnsNotFound()
        {
            // Act
            var result = _controller.DeleteWorkoutRoutine(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_DeleteWorkoutRoutine_ValidRoutine_ReturnsOk()
        {
            // Arrange
            var routine =  new WorkoutRoutine { Day = "Monday", WorkoutId = 1 };
            _context.WorkoutRoutines.Add(routine);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteWorkoutRoutine(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteWorkoutRoutine_ExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutRoutineController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.DeleteWorkoutRoutine(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }
    }
}