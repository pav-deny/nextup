using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nextup.Tests.Services
{
    public class DashboardServiceTests
    {
        private ApplicationDbContext _context = null!;
        private DashboardService _dashboardService = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDbFactory.Create();
            _dashboardService = new DashboardService(_context);
        }

        [Test]
        public async Task GetAsync_ShouldReturnEarliestUpcomingTaskAsNext()
        {
            //Arrange
            _context.Tasks.Add(new TaskItem { Title = "Later", UserId = "user1", CategoryId = 1, DueDateTime = DateTime.Now.AddDays(3) });
            _context.Tasks.Add(new TaskItem { Title = "Soon", UserId = "user1", CategoryId = 1, DueDateTime = DateTime.Now.AddHours(2) });
            _context.Tasks.Add(new TaskItem { Title = "Past", UserId = "user1", CategoryId = 1, DueDateTime = DateTime.Now.AddDays(-1) });
            await _context.SaveChangesAsync();

            //Act
            var result = await _dashboardService.GetAsync("user1", "Deni", null);

            //Assert
            Assert.That(result.Next, Is.Not.Null);                
            Assert.That(result.Next!.Title, Is.EqualTo("Soon"));
        }

        [Test]
        public async Task GetAsync_ShouldReturnNoNext_WhenUserHasNoUpcomingTasks()
        {
            //Arrange
            _context.Tasks.Add(new TaskItem { Title = "Theirs", UserId = "user2", CategoryId = 1, DueDateTime = DateTime.Now.AddDays(1) });
            await _context.SaveChangesAsync();

            //Act
            var result = await _dashboardService.GetAsync("user1", "Deni", null);

            //Assert
            Assert.That(result.Next, Is.Null);
        }

        [Test]
        public async Task GetAsync_ShouldCalculateDonePercentFromToDos()
        {
            //Arrange
            _context.ToDos.Add(new ToDo { Title = "A", UserId = "user1", CategoryId = 1, IsCompleted = true });
            _context.ToDos.Add(new ToDo { Title = "B", UserId = "user1", CategoryId = 1, IsCompleted = false });
            _context.ToDos.Add(new ToDo { Title = "C", UserId = "user2", CategoryId = 1, IsCompleted = true });
            await _context.SaveChangesAsync();

            //Act
            var result = await _dashboardService.GetAsync("user1", "Deni", null);

            //Assert
            Assert.That(result.DonePercent, Is.EqualTo(50));    
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
