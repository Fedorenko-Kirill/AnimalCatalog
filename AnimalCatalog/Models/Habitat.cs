using Microsoft.Extensions.Hosting;

namespace AnimalCatalog.Models
{
    public class Habitat
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public ICollection<Animal> Animals { get; } = new List<Animal>();
    }
}
