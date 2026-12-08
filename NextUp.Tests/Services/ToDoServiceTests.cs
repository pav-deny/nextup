using Microsoft.EntityFrameworkCore;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Tests;
using NextUp.ViewModels.ToDo;

namespace Nextup.Tests.Services
{
    [TestFixture]
    public class ToDoServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ToDoService _toDoService = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDbFactory.Create();
            _toDoService = new ToDoService(_context);
        }

        [Test]
        public async Task GetListAsync_ShouldReturnOnlyCurrentUserToDos()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo1",
                CategoryId = 1,
                UserId = "user1"
            });

            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo2",
                CategoryId = 1,
                UserId = "user2"
            });

            await _context.SaveChangesAsync();

            //Act
            ToDoListViewModel result = await _toDoService.GetListAsync("user1", ToDoCompletionFilter.All);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Any(i => i.Title == "ToDo1"), Is.True);
            Assert.That(result.Items.Any(i => i.Title == "ToDo2"), Is.False);
        }

        [Test]
        public async Task GetListAsync_ShouldHideTheCompletedItems_WhenCompletionFilterIsSetToOpen()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo1",
                CategoryId = 1,
                UserId = "user1",
                IsCompleted = false
            });

            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo2",
                CategoryId = 1,
                UserId = "user1",
                IsCompleted = true
            });

            await _context.SaveChangesAsync();
            //Act
            var result = await _toDoService.GetListAsync("user1", ToDoCompletionFilter.Open);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Any(i => i.Title == "ToDo1"), Is.True);
            Assert.That(result.Items.Any(i => i.Title == "ToDo2"), Is.False);
        }

        [Test]
        public async Task GetListAsync_ShouldHideTheOpenItems_WhenCompletionFilterIsSetToDone()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo1",
                CategoryId = 1,
                UserId = "user1",
                IsCompleted = false
            });

            _context.ToDos.Add(new ToDo
            {
                Title = "ToDo2",
                CategoryId = 1,
                UserId = "user1",
                IsCompleted = true
            });

            await _context.SaveChangesAsync();
            //Act
            ToDoListViewModel result = await _toDoService.GetListAsync("user1", ToDoCompletionFilter.Done);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Any(i => i.Title == "ToDo1"), Is.False);
            Assert.That(result.Items.Any(i => i.Title == "ToDo2"), Is.True);
        }

        [Test]
        public async Task GetListAsync_ShouldCountTotalAndDoneItemsBeforeFiltering()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Title = "A",
                CategoryId = 1,
                UserId = "user",
                IsCompleted = false
            });

            _context.ToDos.Add(new ToDo
            {
                Title = "B",
                CategoryId = 1,
                UserId = "user",
                IsCompleted = true
            });

            _context.ToDos.Add(new ToDo
            {
                Title = "C",
                CategoryId = 1,
                UserId = "user",
                IsCompleted = true
            });

            await _context.SaveChangesAsync();

            //Act
            ToDoListViewModel result = await _toDoService.GetListAsync("user", ToDoCompletionFilter.Open);

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.TotalCount, Is.EqualTo(3));
            Assert.That(result.DoneCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetFormAsync_ShouldReturnNull_WhenAccessingAnotherUsersToDo()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Id = 1,
                Title = "ToDo1",
                CategoryId = 1,
                UserId = "user1",
                IsCompleted = false
            });

            await _context.SaveChangesAsync();

            //Act
            ToDoFormViewModel? result = await _toDoService.GetFormAsync(1, "user2");

            //Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task CreateAssync_ShouldSetUserIdAndCreatedDateAndSetIsCompletedToFalse()
        {
            //Arrange
            ToDoFormViewModel form = new ToDoFormViewModel
            {
                Id = 1,
                Title = "ToDo",
                CategoryId = 1
            };

            DateTime before = DateTime.UtcNow;

            //Act
            await _toDoService.CreateAsync(form, "user1");

            ToDo saved = _context.ToDos.Single();

            //Assert
            Assert.That(saved.UserId, Is.EqualTo("user1"));
            Assert.That(saved.CreatedDate, Is.GreaterThanOrEqualTo(before));
            Assert.That(saved.IsCompleted, Is.False);
        }

        [Test]
        public async Task UpdateAsync_ShouldChangeTitleAndCategory()
        {
            //Arrange
            ToDoFormViewModel createForm = new ToDoFormViewModel
            {
                Id = 1,
                Title = "ToDo",
                CategoryId = 1
            };

            await _toDoService.CreateAsync(createForm, "user1");

            ToDoFormViewModel updateForm = new ToDoFormViewModel
            {
                Id = 1,
                Title = "ToDo Updated",
                CategoryId = 2
            };

            //Act
            await _toDoService.UpdateAsync(updateForm, "user1");

            ToDo updated = _context.ToDos.Single();

            //Assert
            Assert.That(updated.Title, Is.EqualTo("ToDo Updated"));
            Assert.That(updated.CategoryId, Is.EqualTo(2));
        }

        [Test]
        public async Task UpdateAsync_ShouldReturnFalse_WhenUpdatingAnotheUserToDo()
        {
            //Arrange
            ToDoFormViewModel createForm = new ToDoFormViewModel
            {
                Id = 1,
                Title = "ToDo",
                CategoryId = 1
            };

            await _toDoService.CreateAsync(createForm, "user1");

            ToDoFormViewModel updateForm = new ToDoFormViewModel
            {
                Id = 1,
                Title = "ToDo Updated",
                CategoryId = 2
            };

            //Act
            bool updated = await _toDoService.UpdateAsync(updateForm, "user2");

            //Assert
            Assert.That(updated, Is.False);
        }

        [Test]
        public async Task ToggleAsync_ShouldFlipIsCompleted() //Flip - make it from Open to Done and from Done to Open
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Id = 1,
                Title = "ToDo1",
                CategoryId = 1,
                UserId = "user",
                IsCompleted = false
            });

            _context.ToDos.Add(new ToDo
            {
                Id = 2,
                Title = "ToDo2",
                CategoryId = 1,
                UserId = "user",
                IsCompleted = true
            });

            await _context.SaveChangesAsync();

            //Act
            await _toDoService.ToggleAsync(1, "user");
            await _toDoService.ToggleAsync(2, "user");

            ToDo completed = await _context.ToDos.Where(td => td.Id == 1).FirstOrDefaultAsync();
            ToDo open = await _context.ToDos.Where(td => td.Id == 2).FirstOrDefaultAsync();

            //Assert
            Assert.That(completed.IsCompleted, Is.True);
            Assert.That(open.IsCompleted, Is.False);
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnTrueAndRemoveSelectedToDo()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Id = 1,
                Title = "ToDo",
                CategoryId = 1,
                UserId = "user"
            });

            await _context.SaveChangesAsync();

            //Act
            bool isDeleted = await _toDoService.DeleteAsync(1, "user");

            bool exists = _context.ToDos.Any();

            //Assert
            Assert.That(isDeleted, Is.True);
            Assert.That(exists, Is.False);
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnFalseAndNotRemoveAnything_WhenTryingToDeleteAnotherUserToDo()
        {
            //Arrange
            _context.ToDos.Add(new ToDo
            {
                Id = 1,
                Title = "ToDo",
                CategoryId = 1,
                UserId = "user1"
            });

            await _context.SaveChangesAsync();

            //Act
            bool isDeleted = await _toDoService.DeleteAsync(1, "user2");
            bool isExisting = _context.ToDos.Any();

            //Assert
            Assert.That(isDeleted, Is.False);
            Assert.That(isExisting, Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
