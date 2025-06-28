using AnimalCatalog.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace AnimalCatalog.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Habitat> Habitats { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
    }
}
