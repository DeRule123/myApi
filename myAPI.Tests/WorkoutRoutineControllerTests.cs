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
    }
}