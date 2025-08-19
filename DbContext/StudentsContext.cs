using Microsoft.EntityFrameworkCore;
using MyEFApi.Models;

namespace MyEFApi.DbContext
{
    public class AppDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Students> Students { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
