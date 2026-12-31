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
using System.Text.RegularExpressions;
namespace myAPI.Tests
{
    [TestFixture]
    public class LearningControllerTests
    {
        private DataContext _testContext;
        private LearningController _controller;

        private ApiFactory _factory = null!;
        private HttpClient _client = null!;

        [SetUp]
        public void SetUp()
        {
            var databaseName = "TestDatabase_" + Guid.NewGuid().ToString("N");
            var options = new DbContextOptionsBuilder<DataContext>()
                .UseInMemoryDatabase(databaseName)
                .Options;

            _testContext = new DataContext(options);
            _controller = new LearningController(_testContext);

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
        public void Test_GetAll_EmptyDB_ReturnsNotFound()
        {
            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Test_GetAll_WhenCalledWithValidDB_ReturnsAllLearningItems()
        {
            // Arrange
            var learning1 = new Learning
            {
                Day = "Monday",
                Subjects = new List<string> { "Personal projects", "Job applications" }
            };

            var learning2 = new Learning
            {
                Day = "Tuesday",
                Subjects = new List<string> { "Group project", "Cloud course" }
            };

            var learnings = new List<Learning> { learning1, learning2 };

            _testContext.Learnings.AddRange([learning1, learning2]);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<Learning>>());
            Assert.That(result.Value, Is.EquivalentTo(learnings));
        }

        [Test]
        public void Test_GetAll_WhenExceptionOccurs_ReturnsInternalServerError()
        {
            // Arrange
            _testContext?.Dispose();

            // Act
            var result = _controller.GetAll().Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<ObjectResult>());
            var objectResult = (ObjectResult)result.Result;
            Assert.That(objectResult.StatusCode, Is.EqualTo(500));
        }

        [Test]
        public void Test_GetDaysForSubject_NoEntriesForDay_ReturnsNotFound()
        {
            // Arrange
            var learning = new Learning
            {
                Day = "Monday",
                Subjects = new List<string> { "Personal project", "Group project" }
            };
            _testContext.Learnings.Add(learning);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetDaysForSubject("Cloud courses").Result;

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public void Test_GetDaysForSubject_OneValidEntry_ReturnsListWithOneItem()
        {
            // Arrange
            var learning = new Learning
            {
                Day = "Monday",
                Subjects = new List<string> { "Personal project", "Group project" }
            };

            _testContext.Learnings.Add(learning);
            _testContext.SaveChanges();

            // Act
            var result = _controller.GetDaysForSubject("Personal project").Result;

            // Assert
            Assert.That(result.Value, Is.InstanceOf<IEnumerable<string>>());
            Assert.That(result.Value.Count(), Is.EqualTo(1));
        }
    }
}