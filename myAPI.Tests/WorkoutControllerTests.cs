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
    public class WorkoutControllerTests
    {
        private DataContext _context;
        private WorkoutController _controller;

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
            _controller = new WorkoutController(_context);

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
        public void Test_GetAllWorkouts_WhenNoWorkouts_ReturnsEmptyList()
        {
            // Act
            var result = _controller.GetAllWorkouts().Result;

            // Assert
            Assert.That(result.Value, Is.Empty);
        }

        [Test]
        public void Test_GetAllWorkouts_WhenDBEmpty_ReturnsColleciton()
        {
            // Arrange
            var emptyWorkouts = new List<Workout>();

            // Act
            var result = _controller.GetAllWorkouts().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<Workout>>());
        }

        [Test]
        public void Test_GetAllWorkouts_WhenCalled_ReturnsAllWorkouts()
        {
            // Arrange
            var workouts = new List<Workout>
            {
                new Workout { Id = 1, Variant = "Variant1", Exercises = new List<string> { "Exercise1", "Exercise2" } },
                new Workout { Id = 2, Variant = "Variant2", Exercises = new List<string> { "Exercise3", "Exercise4" } }
            };

            _context.Workouts.AddRange(workouts);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAllWorkouts().Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(workouts.Count));
        }

        [Test]
        public void Test_GetAllExcersisesForVariant_WhenNoWorkouts_ReturnsStringColleciton()
        {
            // Act
            var result = _controller.GetAllExercisesForVariant("NonExistentVariant").Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<string>>());
        }

        [Test]
        public void Test_GetAllExercisesForVariant_WhenNoWorkouts_ReturnsListWithErrorMessage()
        {
            // Act
            var result = _controller.GetAllExercisesForVariant("NonExistentVariant").Result;

            // Assert
            Assert.That(result.Value.First(), Does.Contain("No workouts found for variant NonExistentVariant"));
        }

        [Test]
        public void Test_GetAllExcercisesForVariant_WhenMultipleOfVariant_ReturnsAllExercises()
        {
            // Arrange
            var workouts = new List<Workout>
            {
                new Workout { Id = 1, Variant = "Variant1", Exercises = new List<string> { "Exercise1", "Exercise2" } },
                new Workout { Id = 2, Variant = "Variant1", Exercises = new List<string> { "Exercise3", "Exercise4" } }
            };

            _context.Workouts.AddRange(workouts);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAllExercisesForVariant("Variant1").Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(4));
            Assert.That(result.Value, Does.Contain("Exercise1"));
            Assert.That(result.Value, Does.Contain("Exercise2"));
            Assert.That(result.Value, Does.Contain("Exercise3"));
            Assert.That(result.Value, Does.Contain("Exercise4"));
        }

        [Test]
        public void Test_GetAllExcercisesForVariant_WhenSingleOfVariant_ReturnsAllExercises()
        {
            // Arrange
            var workouts = new List<Workout>
            {
                new Workout { Id = 1, Variant = "Variant1", Exercises = new List<string> { "Exercise1", "Exercise2" } },
                new Workout { Id = 2, Variant = "Variant2", Exercises = new List<string> { "Exercise3", "Exercise4" } }
            };

            _context.Workouts.AddRange(workouts);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAllExercisesForVariant("Variant1").Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(2));
            Assert.That(result.Value, Does.Contain("Exercise1"));
            Assert.That(result.Value, Does.Contain("Exercise2"));
        }

        [Test]
        public void Test_GetAllExercisesForWorkout_WhenNoWorkout_ReturnsStringColleciton()
        {
            // Act
            var result = _controller.GetAllExercisesForWorkout(999).Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<string>>());
        }

        [Test]
        public void Test_GetAllExercisesForWorkout_WhenNoWorkout_ReturnsListWithErrorMessage()
        {
            // Act
            var result = _controller.GetAllExercisesForWorkout(999).Result;

            // Assert
            Assert.That(result.Value.First(), Does.Contain("No workout found with id 999"));
        }

        [Test]
        public void Test_GetAllExercisesForWorkout_WhenWorkoutExists_ReturnsExercises()
        {
            // Arrange
            var workout = new Workout { Id = 1, Variant = "Variant1", Exercises = new List<string> { "Exercise1", "Exercise2" } };
            _context.Workouts.Add(workout);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAllExercisesForWorkout(1).Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(2));
            Assert.That(result.Value, Does.Contain("Exercise1"));
            Assert.That(result.Value, Does.Contain("Exercise2"));
        }

        [Test]
        public void Test_GetAllExcerisesForWorkout_WhenMultipleWorkoutsExist_ReturnsExercisesForSpecificWorkout()
        {
            // Arrange
            var workouts = new List<Workout>
            {
                new Workout { Id = 1, Variant = "Variant1", Exercises = new List<string> { "Exercise1", "Exercise2" } },
                new Workout { Id = 2, Variant = "Variant2", Exercises = new List<string> { "Exercise3", "Exercise4" } }
            };

            _context.Workouts.AddRange(workouts);
            _context.SaveChanges();

            // Act
            var result = _controller.GetAllExercisesForWorkout(2).Result;

            // Assert
            Assert.That(result.Value.Count(), Is.EqualTo(2));
            Assert.That(result.Value, Does.Contain("Exercise3"));
            Assert.That(result.Value, Does.Contain("Exercise4"));
        }

        [Test]
        public void Test_AddWorkout_WhenCalledWithValidWorkout_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var newWorkout = new Workout { Variant = "Variant3", Exercises = new List<string> { "Exercise5", "Exercise6" } };

            // Act
            var result = _controller.AddWorkout(newWorkout).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public void Test_AddWorkout_WhenCalledWithValidWorkout_AddsWorkoutToDatabase()
        {
            // Arrange
            var newWorkout = new Workout { Variant = "Variant4", Exercises = new List<string> { "Exercise7", "Exercise8" } };

            // Act
            var result = _controller.AddWorkout(newWorkout).Result;

            // Assert
            var addedWorkout = _context.Workouts.FirstOrDefault(w => w.Variant == "Variant4");
            Assert.That(addedWorkout.Exercises, Is.EqualTo(newWorkout.Exercises));
        }

        [Test]
        public void Test_AddWorkout_WhenCalledEncountersException_ReturnsInternvalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            var newWorkout = new Workout { Variant = "Variant5", Exercises = new List<string> { "Exercise9", "Exercise10" } };

            // Act
            var result = controller.AddWorkout(newWorkout).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_AddWorkout_WhenCalledWithInvalidModelState_ReturnsBadRequest()
        {
            // Act
            var response = _client.PostAsJsonAsync("/home/workout/add", new { }).Result;

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }

        [Test]
        public void Test_AddExerciseForWorkout_WhenCalledWithValidWorkout_ReturnsOk()
        {
            // Arrange
            var newWorkout = new Workout { Id = 1,Variant = "Variant6", Exercises = new List<string> { "Exercise11", "Exercise12" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.AddExerciseForWorkout(newWorkout.Id, "Exercise13").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_AddExerciseForWorkout_WhenCalledWithValidWorkout_AddsExerciseToWorkout()
        {
            // Arrange
            var newWorkout = new Workout { Id = 2, Variant = "Variant7", Exercises = new List<string> { "Exercise14", "Exercise15" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.AddExerciseForWorkout(newWorkout.Id, "Exercise16").Result;

            // Assert
            var updatedWorkout = _context.Workouts.FirstOrDefault(w => w.Id == newWorkout.Id);
            Assert.That(updatedWorkout.Exercises, Does.Contain("Exercise16"));
        }

        [Test]
        public void Test_AddExerciseForWorkout_WhenCalledWithInvalidWorkout_ReturnsNotFound()
        {
            // Act
            var result = _controller.AddExerciseForWorkout(999, "Exercise17").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_AddExerciseForWorkout_WhenCalledEncountersException_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.AddExerciseForWorkout(1, "Exercise18").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_DeleteExerciseFromWorkout_NotWorkout_ReturnsNotFound()
        {
            // Act
            var result = _controller.DeleteExerciseFromWorkout(999, "Exercise19").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_DeleteExerciseFromWorkout_WhenWorkoutDoesNotContainExercise_ReturnsExpectationFailed()
        {
            // Arrange
            var newWorkout = new Workout { Id = 3, Variant = "Variant8", Exercises = new List<string> { "Exercise20", "Exercise21" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteExerciseFromWorkout(newWorkout.Id, "Exercise22").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(417));
        }

        [Test]
        public void Test_DeleteExerciseFromWorkout_WhenWorkoutContainsExercise_RemovesExerciseAndReturnsOk()
        {
            // Arrange
            var newWorkout = new Workout { Id = 4, Variant = "Variant9", Exercises = new List<string> { "Exercise23", "Exercise24" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteExerciseFromWorkout(newWorkout.Id, "Exercise23").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
            var updatedWorkout = _context.Workouts.FirstOrDefault(w => w.Id == newWorkout.Id);
            Assert.That(updatedWorkout.Exercises, Does.Not.Contain("Exercise23"));
        }

        [Test]
        public void Test_DeleteExerciseFromWorkout_WhenCalledEncountersException_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.DeleteExerciseFromWorkout(1, "Exercise25").Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_DeleteExerciseFromWorkout_WhenCalledWithValidWorkoutAndExercise_RemovesExerciseFromWorkout()
        {
            // Arrange
            var newWorkout = new Workout { Id = 5, Variant = "Variant10", Exercises = new List<string> { "Exercise26", "Exercise27" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteExerciseFromWorkout(newWorkout.Id, "Exercise26").Result;

            // Assert
            var updatedWorkout = _context.Workouts.FirstOrDefault(w => w.Id == newWorkout.Id);
            Assert.That(updatedWorkout.Exercises, Does.Not.Contain("Exercise26"));
        }

        [Test]
        public void Test_DeleteWorkout_InvalidWorkoutId_ReturnsNotFound()
        {
            // Act
            var result = _controller.DeleteWorkout(999).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_DeleteWorkout_ValidWorkoutId_ReturnsOk()
        {
            // Arrange
            var newWorkout = new Workout { Id = 6, Variant = "Variant11", Exercises = new List<string> { "Exercise28", "Exercise29" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteWorkout(newWorkout.Id).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>());
        }

        [Test]
        public void Test_DeleteWorkout_ValidWorkoutId_RemovesWorkoutFromDatabase()
        {
            // Arrange
            var newWorkout = new Workout { Id = 7, Variant = "Variant12", Exercises = new List<string> { "Exercise30", "Exercise31" } };
            _context.Workouts.Add(newWorkout);
            _context.SaveChanges();

            // Act
            var result = _controller.DeleteWorkout(newWorkout.Id).Result;

            // Assert
            var deletedWorkout = _context.Workouts.FirstOrDefault(w => w.Id == newWorkout.Id);
            Assert.That(deletedWorkout, Is.Null);
        }

        [Test]
        public void Test_DeleteWorkout_WhenCalledEncountersException_ReturnsInternalServerError()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new WorkoutController(mockContext.Object);

            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = controller.DeleteWorkout(1).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }
    }
}