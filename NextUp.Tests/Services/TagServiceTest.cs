using Microsoft.EntityFrameworkCore;
using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.ViewModels.Tag;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NextUp.Tests.Services
{
    [TestFixture]
    public class TagServiceTest
    {
        private ApplicationDbContext _context = null!;
        private TagService _tagService = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDbFactory.Create();
            _tagService = new TagService(_context);
        }

        [Test]
        public async Task CreateAsync_ShouldTrimNameAndSetUserId()
        {
            //Arrange
            var form = new TagFormViewModel { Name = "  urgent  ", CategoryId = 1 };

            //Act
            await _tagService.CreateAsync(form, "user1");

            Tag saved = _context.Tags.Single();

            //Assert
            Assert.That(saved.Name, Is.EqualTo("urgent"));
            Assert.That(saved.UserId, Is.EqualTo("user1"));
        }

        [Test]
        public async Task GetListAsync_ShouldReturnOnlyCurrentUserTags()
        {
            //Arrange
            _context.Tags.Add(new Tag { Name = "mine", CategoryId = 1, UserId = "user1" });
            _context.Tags.Add(new Tag { Name = "theirs", CategoryId = 1, UserId = "user2" });
            await _context.SaveChangesAsync();

            //Act
            var result = await _tagService.GetListAsync("user1");

            //Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.Items.Single().Name, Is.EqualTo("mine"));
        }

        [Test]
        public async Task UpdateAsync_ShouldChangeNameAndSave_AndReturnFalseForAnotherUser()
        {
            //Arrange
            _context.Tags.Add(new Tag { Id = 1, Name = "old", CategoryId = 1, UserId = "user1" });
            await _context.SaveChangesAsync();

            var form = new TagFormViewModel { Id = 1, Name = "new", CategoryId = 1 };

            //Act
            bool otherUser = await _tagService.UpdateAsync(form, "user2");
            bool owner = await _tagService.UpdateAsync(form, "user1");

            //Assert
            Assert.That(otherUser, Is.False);
            Assert.That(owner, Is.True);
            Assert.That(_context.Tags.Single().Name, Is.EqualTo("new"));
        }

        [Test]
        public async Task DeleteAsync_ShouldRemoveTag_AndReturnFalseForAnotherUser()
        {
            //Arrange
            _context.Tags.Add(new Tag { Id = 1, Name = "t", CategoryId = 1, UserId = "user1" });
            await _context.SaveChangesAsync();

            //Act
            bool otherUser = await _tagService.DeleteAsync(1, "user2");
            bool owner = await _tagService.DeleteAsync(1, "user1");

            //Assert
            Assert.That(otherUser, Is.False);
            Assert.That(owner, Is.True);
            Assert.That(_context.Tags.Any(), Is.False);
        }

        [Test]
        public async Task IsDuplicateAsync_ShouldOnlyMatchSameNameInSameCategory()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#111111", UserId = "user1" });
            _context.Tags.Add(new Tag { Id = 1, Name = "urgent", CategoryId = 1, UserId = "user1" });
            await _context.SaveChangesAsync();

            //Act
            bool same = await _tagService.IsDuplicateAsync("urgent", 1, "user1", null);
            bool otherCategory = await _tagService.IsDuplicateAsync("urgent", 2, "user1", null);
            bool editingItself = await _tagService.IsDuplicateAsync("urgent", 1, "user1", 1);

            //Assert
            Assert.That(same, Is.True);
            Assert.That(otherCategory, Is.False);
            Assert.That(editingItself, Is.False);
        }

        [Test]
        public async Task AreUsableAsync_ShouldAllowChosenCategoryAndGlobalTags_ButNotOtherCategories()
        {
            //Arrange
            _context.Categories.Add(new Category { Id = 2, Name = "Work", ColorHex = "#111111", UserId = "user1" });
            _context.Categories.Add(new Category { Id = 3, Name = "Home", ColorHex = "#111111", UserId = "user1" });
            _context.Tags.Add(new Tag { Id = 1, Name = "global", CategoryId = 1, UserId = "user1" });
            _context.Tags.Add(new Tag { Id = 2, Name = "work", CategoryId = 2, UserId = "user1" });
            _context.Tags.Add(new Tag { Id = 3, Name = "home", CategoryId = 3, UserId = "user1" });
            await _context.SaveChangesAsync();

            //Act
            bool allowed = await _tagService.AreUsableAsync(new List<int> { 1, 2 }, 2, "user1");
            bool wrongCategory = await _tagService.AreUsableAsync(new List<int> { 3 }, 2, "user1");

            //Assert
            Assert.That(allowed, Is.True);
            Assert.That(wrongCategory, Is.False);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
