using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Tests;
using static NextUp.Common.ValidationConstants.CommonCategoryConstants;

namespace Nextup.Tests.Services
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private ApplicationDbContext _context = null!;
        private CategoryService _categoryService = null!;

        [SetUp]
        public void Setup()
        {
            _context = TestDbFactory.Create();
            _categoryService = new CategoryService(_context);
            _context.Database.EnsureCreated();
        }

        [Test]
        public async Task IsUsableAsync_ShouldReturnTrue_WhenCategoryIsOwnedByUser()
        {
            //Arrange
            Category category = new Category()
            {
                Name = "Category",
                ColorHex = "FFFFFF",
                UserId = "user1"
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            //Act
            bool isUsable = await _categoryService.IsUsableAsync(category.Id, "user1");

            //Assert
            Assert.That(isUsable, Is.True);
        }

        [Test]
        public async Task IsUsableAsync_ShouldReturnFalse_WhenCategoryIsOwnedByOtherUser()
        {
            //Arrange
            Category category = new Category()
            {
                Name = "Category",
                ColorHex = "FFFFFF",
                UserId = "user1"
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            //Act
            bool isUsable = await _categoryService.IsUsableAsync(category.Id, "user2");

            //Assert
            Assert.That(isUsable, Is.False);
        }

        [Test]
        public async Task IsUsableAsync_ShouldReturnTrue_WhenCategoryIsGlobal()
        {
            //Act
            bool isUsable = await _categoryService.IsUsableAsync(GlobalCategoryId, "user");

            //Assert
            Assert.That(isUsable, Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
