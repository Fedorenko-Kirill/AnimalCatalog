namespace AnimalCatalog.Models
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public Gender Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Description { get; set; }
        public string? PhotoPath { get; set; }
        public int? HabitatId { get; set; }
        public Habitat? Habitat { get; set; }
    }
}
