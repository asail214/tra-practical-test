using Microsoft.EntityFrameworkCore;
using traPracticalTest.Models;

namespace traPracticalTest.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

    }
}
