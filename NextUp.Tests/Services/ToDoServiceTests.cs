using NextUp.Data;
using NextUp.Models;
using NextUp.Services;
using NextUp.Tests;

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
        public async Task GetAllAsync_ShouldReturnOnlyCurrentUserToDos()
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
            List<ToDo> result = await _toDoService.GetAlLAsync("user1");

            //Assert
            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result[0].Title, Is.EqualTo("ToDo1"));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }
    }
}
