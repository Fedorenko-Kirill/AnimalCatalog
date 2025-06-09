using AnimalCatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimalCatalog.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Animal> Animals { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
    }
}
