using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NextUp.Data;
using NUnit.Framework;
using NextUp.Models;
using NextUp.Services;
using Microsoft.EntityFrameworkCore;

namespace Nextup.Tests.Services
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
        public async Task GetAllAsync_ShouldReturnOnlySelectedUserTags()
        {
            //Arrange
            _context.Tags.Add(new Tag
            {
                Name = "TagA",
                CategoryId = 1,
                UserId = "user1"
            });

            _context.Tags.Add(new Tag
            {
                Name = "TagB",
                CategoryId = 2,
                UserId = "user2"
            });

            await _context.SaveChangesAsync();

            //Act
            List<Tag> result = await _tagService.GetAllAsync("user1");

            //Assert
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("TagA"));
        }

        [Test]
        public async Task GetByIdAsync_ShouldReturnNull_WhenGettingOtherUserTags()
        {
            //Arragne
            Tag tag = new Tag
            {
                Name = "TagA",
                CategoryId = 1,
                UserId = "user1"
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            //Act
            Tag? result = await _tagService.GetByIdAsync(tag.Id, "user2");

            //Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task UpdateAsync_ShouldReturnFalseAndChangeNothing_WhenUsingOtherUsersTags()
        {
            //Arrange
            Tag tag = new Tag
            {
                Name = "Original",
                CategoryId = 1,
                UserId = "user1"
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            //Act
            Tag changedTag = new Tag
            {
                Name = "Changed",
                CategoryId = 1
            };

            bool output = await _tagService.UpdateAsync(changedTag, "user2");

            //Assert
            Assert.That(output, Is.False);
            Assert.That(tag, Is.Not.EqualTo(changedTag));
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnFalseAndRemoveNothing_WhenDeletingOtherUsersTags()
        {
            //Arrange
            Tag tag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user1"
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            //Act
            bool output = await _tagService.DeleteAsync(tag.Id, "user2");

            bool doesExist = await _context.Tags.AnyAsync(t => t.Id == tag.Id);

            //Assert
            Assert.That(output, Is.False);
            Assert.That(doesExist, Is.True);
        }

        [Test]
        public async Task IsDuplicateAsync_ShouldReturnTrue_WhenTagsHaveSameNameAndCategory()
        {
            //Arrange
            Tag firstTag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user"
            };

            _context.Tags.Add(firstTag);
            await _context.SaveChangesAsync();

            Tag secondTag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user"
            };

            //Act
            bool isDuplicate = await _tagService.IsDuplicateAsync(secondTag, "user");

            //Assert
            Assert.That(isDuplicate, Is.True);
        }

        [Test]
        public async Task IsDuplicateAsync_ShouldReturnFalse_WhenTagsHaveSameNameButDifferentCategory()
        {
            //Arrange
            Tag firstTag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user"
            };

            _context.Tags.Add(firstTag);
            await _context.SaveChangesAsync();

            Tag secondTag = new Tag
            {
                Name = "Tag",
                CategoryId = 2,
                UserId = "user"
            };

            //Act
            bool isDuplicate = await _tagService.IsDuplicateAsync(secondTag, "user");

            //Assert
            Assert.That(isDuplicate, Is.False);
        }

        [Test]
        public async Task IsDuplicateAsync_ShouldReturnFalse_WhenTagsHaveSameNameAndCategoryButFromDifferentUsers()
        {
            //Arrange
            Tag firstTag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user1"
            };

            _context.Tags.Add(firstTag);
            await _context.SaveChangesAsync();

            Tag secondTag = new Tag
            {
                Name = "Tag",
                CategoryId = 1,
                UserId = "user2"
            };

            //Act
            bool isDuplicate = await _tagService.IsDuplicateAsync(secondTag, "user");

            //Assert
            Assert.That(isDuplicate, Is.False);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
