
using IntelliSearch.Api.Entity;
using Microsoft.EntityFrameworkCore;
namespace IntelliSearch.Api.Data
{
  

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Example table
        public DbSet<User> Users { get; set; }
    }

}
