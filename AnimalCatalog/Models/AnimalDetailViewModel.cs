namespace AnimalCatalog.Models
{
    public class AnimalDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string GenderString { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Description { get; set; }
        public IFormFile? PhotoFile { get; set; }
        public string? PhotoPath { get; set; }
        public int? HabitatId { get; set; }
        public string? HabitatType { get; set; }
    }
}