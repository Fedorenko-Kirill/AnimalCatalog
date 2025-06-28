using Microsoft.AspNetCore.Http;
namespace AnimalCatalog.Models
{
    public class AnimalDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public int? HabitatId { get; set; }
        public Gender Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Description { get; set; }
        public string? PhotoPath { get; set; }
    }
}
   