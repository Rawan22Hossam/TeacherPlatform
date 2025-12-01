using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Models;

namespace TeacherPlatform.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Content> Contents { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
