using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Services.Interfaces;
using NextUp.Tests;
using NextUp.ViewModels.TaskItem;
using NextUp.ViewModels.ToDo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nextup.Tests.Services
{
    [TestFixture]
    public class TaskServiceTests
    {
        private ApplicationDbContext _context = null!;
        private TaskService _taskService = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDbFactory.Create();
            _taskService = new TaskService(_context);
        }

        private async Task AddTaskAsync(int id, string title, string userId, DateTime due, int categoryId = 1)
        {
            _context.Tasks.Add(new TaskItem
            {
                Id = id,
                Title = title,
                UserId = userId,
                CategoryId = categoryId,
                DueDateTime = due
            });

            await _context.SaveChangesAsync();
        }

        [Test]
        public async Task CreateAsync_ShouldSaveTaskWithUserId_WhenFormIsValid()
        {
            //Arrange
            var form = new TaskFormViewModel
            {
                Title = "Finish report",
                DueDateTime = DateTime.Now.AddDays(1),
                CategoryId = 1,
                SelectedTagIds = new List<int>()
            };

            //Act
            await _taskService.CreateAsync(form, "user1");

            TaskItem saved = _context.Tasks.Single();

            //Assert
            Assert.That(saved.Title, Is.EqualTo("Finish report"));
            Assert.That(saved.UserId, Is.EqualTo("user1"));
            Assert.That(saved.CategoryId, Is.EqualTo(1));
        }

        [Test]
        public async Task CreateAsync_ShouldSaveTagLinks_WhenTagsAreSelected()
        {
            //Arrange
            Tag tag = new Tag { Name = "urgent", CategoryId = 1, UserId = "user1" };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            var form = new TaskFormViewModel
            {
                Title = "Finish report",
                DueDateTime = DateTime.Now.AddDays(1),
                CategoryId = 1,
                SelectedTagIds = new List<int> { tag.Id }
            };

            //Act
            await _taskService.CreateAsync(form, "user1");

            //Assert
            Assert.That(_context.TaskTags.Count(), Is.EqualTo(1));
            Assert.That(_context.TaskTags.Single().TagId, Is.EqualTo(tag.Id));
        }

        [Test]
        public async Task GetListAsync_ShouldReturnOnlyCurrentUserTasks()
        {
            //Arrange
            await AddTaskAsync(1, "Task1", "user1", DateTime.Now.AddDays(1));
            await AddTaskAsync(2, "Task2", "user2", DateTime.Now.AddDays(1));

            //Act
            var result = await _taskService.GetListAsync("user1", null, null, null, TaskDueFilter.All, 1, 10);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Any(i => i.Title == "Task1"), Is.True);
            Assert.That(result.Items.Any(i => i.Title == "Task2"), Is.False);
        }

        [Test]
        public async Task GetListAsync_ShouldFilterByTitle_WhenSearchIsGiven()
        {
            //Arrange
            await AddTaskAsync(1, "Buy milk", "user1", DateTime.Now.AddDays(1));
            await AddTaskAsync(2, "Write report", "user1", DateTime.Now.AddDays(1));

            //Act
            var result = await _taskService.GetListAsync("user1", "milk", null, null, TaskDueFilter.All, 1, 10);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().Title, Is.EqualTo("Buy milk"));
        }

        [Test]
        public async Task GetListAsync_ShouldFilterByCategory_WhenCategoryIdIsGiven()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#112233", UserId = "user1" });
            await _context.SaveChangesAsync();

            await AddTaskAsync(1, "Task1", "user1", DateTime.Now.AddDays(1), 1);
            await AddTaskAsync(2, "Task2", "user1", DateTime.Now.AddDays(1), 2);

            //Act
            var result = await _taskService.GetListAsync("user1", null, 2, null, TaskDueFilter.All, 1, 10);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().Title, Is.EqualTo("Task2"));
        }

        [Test]
        public async Task GetListAsync_ShouldFilterByTag_WhenTagIdIsGiven()
        {
            //Arrange
            Tag tag = new Tag { Name = "urgent", CategoryId = 1, UserId = "user1" };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            await AddTaskAsync(1, "Tagged", "user1", DateTime.Now.AddDays(1));
            await AddTaskAsync(2, "Plain", "user1", DateTime.Now.AddDays(1));

            _context.TaskTags.Add(new TaskTag { TaskId = 1, TagId = tag.Id });
            await _context.SaveChangesAsync();

            //Act
            var result = await _taskService.GetListAsync("user1", null, null, tag.Id, TaskDueFilter.All, 1, 10);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().Title, Is.EqualTo("Tagged"));
        }

        [Test]
        public async Task GetListAsync_ShouldSeparateUpcomingAndPassedTasks()
        {
            //Arrange
            await AddTaskAsync(1, "Future", "user1", DateTime.Now.AddDays(2));
            await AddTaskAsync(2, "Past", "user1", DateTime.Now.AddDays(-2));

            //Act
            var upcoming = await _taskService.GetListAsync("user1", null, null, null, TaskDueFilter.Upcoming, 1, 10);
            var passed = await _taskService.GetListAsync("user1", null, null, null, TaskDueFilter.Passed, 1, 10);

            //Assert
            Assert.That(upcoming.Items.Single().Title, Is.EqualTo("Future"));
            Assert.That(passed.Items.Single().Title, Is.EqualTo("Past"));
        }

        [Test]
        public async Task GetListAsync_ShouldReturnOnlyTheRemainingTasksOnTheLastPage()
        {
            //Arrange
            for (int i = 1; i <= 12; i++)
            {
                await AddTaskAsync(i, $"Task{i}", "user1", DateTime.Now.AddDays(i));
            }

            //Act
            var result = await _taskService.GetListAsync("user1", null, null, null, TaskDueFilter.All, 2, 10);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task UpdateAsync_ShouldChangeFieldsAndReplaceTags()
        {
            //Arrange
            Tag tagA = new Tag { Name = "A", CategoryId = 1, UserId = "user1" };
            Tag tagB = new Tag { Name = "B", CategoryId = 1, UserId = "user1" };
            _context.Tags.AddRange(tagA, tagB);
            await _context.SaveChangesAsync();

            await AddTaskAsync(1, "Old title", "user1", DateTime.Now.AddDays(1));
            _context.TaskTags.Add(new TaskTag { TaskId = 1, TagId = tagA.Id });
            await _context.SaveChangesAsync();

            var form = new TaskFormViewModel
            {
                Id = 1,
                Title = "New title",
                DueDateTime = DateTime.Now.AddDays(3),
                CategoryId = 1,
                SelectedTagIds = new List<int> { tagB.Id }
            };

            //Act
            bool updated = await _taskService.UpdateAsync(form, "user1");

            TaskItem task = _context.Tasks.Single();

            //Assert
            Assert.That(updated, Is.True);
            Assert.That(task.Title, Is.EqualTo("New title"));
            Assert.That(_context.TaskTags.Count(), Is.EqualTo(1));
            Assert.That(_context.TaskTags.Single().TagId, Is.EqualTo(tagB.Id));
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveTask_AndReturnFalseForAnotherUser()
        {
            //Arrange
            await AddTaskAsync(1, "Task", "user1", DateTime.Now.AddDays(1));

            //Act
            bool otherUser = await _taskService.DeleteAsync(1, "user2");
            bool existsAfterOtherUser = _context.Tasks.Any();

            bool owner = await _taskService.DeleteAsync(1, "user1");
            bool existsAfterOwner = _context.Tasks.Any();

            //Assert
            Assert.That(otherUser, Is.False);
            Assert.That(existsAfterOtherUser, Is.True);
            Assert.That(owner, Is.True);
            Assert.That(existsAfterOwner, Is.False);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
