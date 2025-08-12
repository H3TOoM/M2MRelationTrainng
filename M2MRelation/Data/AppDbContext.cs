using M2MRelation.Models;
using Microsoft.EntityFrameworkCore;

namespace M2MRelation.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        
    }
}
