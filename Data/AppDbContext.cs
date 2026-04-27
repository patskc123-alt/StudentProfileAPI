using Microsoft.EntityFrameworkCore;
using StudentProfileAPI.Models;

namespace StudentProfileAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }
    }
}
