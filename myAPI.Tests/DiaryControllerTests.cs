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
    public class DiaryControllerTests
    {
        private DataContext _testContext;
        private DiaryController _controller;

        private ApiFactory _factory = null!;
        private HttpClient _client = null!;

        [SetUp]
        public void Setup()
        {
            var databaseName = "TestDatabase_" + Guid.NewGuid().ToString("N");
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            _testContext = new DataContext(options);
            _controller = new DiaryController(_testContext);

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
        public void Test_GetAll_WhenDBempty_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public void Test_GetAll_WhenDBHasEntries_ReturnsCollection()
        {
            // Arrange
            var diaryEntry1 = new DiaryEntry { Entry = "Test Entry 1", Date = DateTime.Now };
            var diaryEntry2 = new DiaryEntry { Entry = "Test Entry 2", Date = DateTime.Now.AddDays(1) };
            _testContext.DiaryEntries.Add(diaryEntry1);
            _testContext.DiaryEntries.Add(diaryEntry2);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<DiaryEntry>>());
            Assert.That(result.Value, Has.Exactly(2).Items);
        }

        [Test]
        public void Test_GetAll_WhenEncountersException_ReturnsInternalServerError()
        {
            // Arrange
            _testContext?.Dispose();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
            var objectResult = result.Result as ObjectResult;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_GetEntry_WhenEntryExists_ReturnsEntry()
        {
            // Arrange
            var entryDate = DateTime.Now.Date;
            var diaryEntry = new DiaryEntry { Entry = "Test Entry", Date = entryDate };
            _testContext.DiaryEntries.Add(diaryEntry);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetEntry(entryDate.ToString("yyyy-MM-dd")).Result;

            // Assert
            Assert.That(result.Value, Is.EqualTo("Test Entry"));
        }

        [Test]
        public void Test_GetEntry_WhenEntryDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var entryDate = DateTime.Now.Date;

            // Act
            var result = _controller.GetEntry(entryDate.ToString("yyyy-MM-dd")).Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Test_GetEntry_WhenDateIsInFuture_ReturnsBadRequest()
        {
            // Arrange
            var futureDate = DateTime.Now.AddDays(1).Date;

            // Act
            var result = _controller.GetEntry(futureDate.ToString("yyyy-MM-dd")).Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void Test_GetEntry_WhenDateIsInvalid_ReturnsBadRequest()
        {
            // Arrange
            var invalidDate = "invalid-date";

            // Act
            var result = _controller.GetEntry(invalidDate).Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public void Test_GetEntry_ExceptionThrown_ReturnsStatusCode500()
        {
            // Arrange
            _testContext.Dispose();

            // Act
            var result = _controller.GetEntry(DateTime.Now.ToString()).Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
            var objectResult = (ObjectResult)result.Result;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_CreateDiaryEntry_WhenValidEntry_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var newEntry = new DiaryEntry { Entry = "New Test Entry", Date = DateTime.Now.Date };

            // Act
            var result = _controller.CreateDiaryEntry(newEntry).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        }

        [Test]
        public void Test_CreateDiaryEntry_WhenInvalidEntry_ReturnsBadRequest()
        {
            // Act
            var response = _client.PostAsJsonAsync("/home/Diary/add", new { Entry = "" }).Result;

            // Assert
            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }

        [Test]
        public void Test_CreateDiaryEntry_WhenExceptionThrown_ReturnsBadRequest()
        {
            // Arrange
            var mockContext = new Mock<DataContext>();
            var controller = new DiaryController(mockContext.Object);
            mockContext.Setup(c => c.SaveChangesAsync(default)).ThrowsAsync(new Exception("Database error"));

            var diaryEntry = new DiaryEntry { Date = DateTime.Now, Entry = "Test entry" };
            
            // Act
            var result = controller.CreateDiaryEntry(diaryEntry).Result;

            // Assert
            Assert.That(result, Is.InstanceOf<ObjectResult>());
            var objectResult = (ObjectResult)result;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }
    }
}