using Microsoft.EntityFrameworkCore;
using NextUp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NextUp.Tests
{
    public class TestDbFactory
    {
        public static ApplicationDbContext Create()
        {
            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            ApplicationDbContext context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            return new ApplicationDbContext(options);
        }
    }
}
