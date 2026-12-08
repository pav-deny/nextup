using NextUp.Common;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Tests;
using NextUp.ViewModels.Category;
using NextUp.ViewModels.TaskItem;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace Nextup.Tests.Services
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private ApplicationDbContext _context = null!;
        private CategoryService _categoryService = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDbFactory.Create();
            _categoryService = new CategoryService(_context);
        }

        [Test]
        public async Task GetListAsync_ShouldReturnGlobalAndOwnCategories_ButNotOthers()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Mine", ColorHex = "#112233", UserId = "user1" });
            _context.Categories.Add(new Category { Id = 3, Name = "Theirs", ColorHex = "#112233", UserId = "user2" });
            await _context.SaveChangesAsync();

            //Act
            var result = await _categoryService.GetListAsync("user1");

            //Assert
            Assert.That(result.Items.Any(c => c.Name == "Mine"), Is.True);
            Assert.That(result.Items.Any(c => c.IsGlobal), Is.True);
            Assert.That(result.Items.Any(c => c.Name == "Theirs"), Is.False);
        }

        [Test]
        public async Task CreateAsync_ShouldTrimNameAndSetUserId()
        {
            //Arrange
            var form = new CategoryFormViewModel { Name = "  Work  ", Color = "#4C6EF5" };

            //Act
            await _categoryService.CreateAsync(form, "user1");

            Category saved = _context.Categories.Single(c => c.UserId == "user1");

            //Assert
            Assert.That(saved.Name, Is.EqualTo("Work"));
        }

        [Test]
        public async Task UpdateAsync_ShouldChangeNameAndColor_AndReturnFalseForAnotherUser()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Old", ColorHex = "#111111", UserId = "user1" });
            await _context.SaveChangesAsync();

            var form = new CategoryFormViewModel { Id = 2, Name = "New", Color = "#222222" };

            //Act
            bool otherUser = await _categoryService.UpdateAsync(form, "user2");
            bool owner = await _categoryService.UpdateAsync(form, "user1");

            Category saved = _context.Categories.Single(c => c.Id == 2);

            //Assert
            Assert.That(otherUser, Is.False);
            Assert.That(owner, Is.True);
            Assert.That(saved.Name, Is.EqualTo("New"));
            Assert.That(saved.ColorHex, Is.EqualTo("#222222"));
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveCategoryWithItsTasksTodosAndTags()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#111111", UserId = "user1" });
            await _context.SaveChangesAsync();

            Tag tag = new Tag { Name = "t", CategoryId = 2, UserId = "user1" };
            _context.Tags.Add(tag);
            _context.Tasks.Add(new TaskItem { Id = 1, Title = "Task", UserId = "user1", CategoryId = 2, DueDateTime = DateTime.Now });
            _context.ToDos.Add(new ToDo { Title = "ToDo", UserId = "user1", CategoryId = 2 });
            await _context.SaveChangesAsync();

            _context.TaskTags.Add(new TaskTag { TaskId = 1, TagId = tag.Id });
            await _context.SaveChangesAsync();

            //Act
            var result = await _categoryService.DeleteAsync(2, "user1");

            //Assert
            Assert.That(result, Is.EqualTo(DeleteResult.Deleted));
            Assert.That(_context.Categories.Any(c => c.Id == 2), Is.False);
            Assert.That(_context.Tasks.Any(), Is.False);
            Assert.That(_context.ToDos.Any(), Is.False);
            Assert.That(_context.Tags.Any(), Is.False);
            Assert.That(_context.TaskTags.Any(), Is.False);
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnProtected_ForGlobalAndNotFound_ForAnotherUser()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#111111", UserId = "user1" });
            await _context.SaveChangesAsync();

            //Act
            var global = await _categoryService.DeleteAsync(1, "user1");
            var other = await _categoryService.DeleteAsync(2, "user2");

            //Assert
            Assert.That(global, Is.EqualTo(DeleteResult.Protected));
            Assert.That(other, Is.EqualTo(DeleteResult.NotFound));
            Assert.That(_context.Categories.Any(c => c.Id == 2), Is.True);
        }

        [Test]
        public async Task IsDuplicateAsync_ShouldDetectSameNameButIgnoreTheCategoryBeingEdited()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#111111", UserId = "user1" });
            await _context.SaveChangesAsync();

            //Act
            bool duplicate = await _categoryService.IsDuplicateAsync("Work", "user1", null); 
            bool sameCategoryEdit = await _categoryService.IsDuplicateAsync("Work", "user1", 2);
            bool otherUser = await _categoryService.IsDuplicateAsync("Work", "user2", null);

            //Assert
            Assert.That(duplicate, Is.True);
            Assert.That(sameCategoryEdit, Is.False);
            Assert.That(otherUser, Is.False);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
