using bilet5.Models;
using Microsoft.EntityFrameworkCore;

namespace bilet5.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Speaker> Speakers { get; set; }
    }
}
