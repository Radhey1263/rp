using demo_back.Model;
using Microsoft.EntityFrameworkCore;

namespace demo_back.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Student> Students { get; set; }
    }
    }

