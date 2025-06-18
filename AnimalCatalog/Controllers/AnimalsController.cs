using AnimalCatalog.Data;
using AnimalCatalog.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalCatalog.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AnimalsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [Route("Animals/DetailsAngular/{id}")]
        [HttpGet]
        public IActionResult DetailsAngular()
        {
            return View();
        }
        [Route("Animals/Details/{id}")]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return NotFound();
            }
            var vm = new AnimalDetailViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                Species = animal.Species,
                GenderString = animal.Gender.ToString(),
                BirthDate = animal.BirthDate,
                Description = animal.Description,
                PhotoPath = animal.PhotoPath
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateAngular()
        {
            return View();
        }

        [Route("api/Animals")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnimalDto>>> GetAll(int loadedCount, int? id, string? name, string? species, Gender? gender )
        {
            var query = _context.Animals.AsQueryable();
            if (id.HasValue)
            {
                query = query.Where(l => l.Id == id.Value);
            }
            if(!string.IsNullOrEmpty(name))
            {
                query = query.Where(l => l.Name.Contains(name));
            }
            if (!string.IsNullOrEmpty(species))
            {
                query = query.Where(l => l.Species.Contains(species));
            }
            if (gender.HasValue)
            {
                query = query.Where(l => l.Gender == gender.Value);
            }
            query = query.OrderBy(a => a.Id);

            return await query
                .Select(a => new AnimalDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Species = a.Species,
                    Gender = a.Gender
                })
                .Skip(loadedCount)
                .Take(20)
                .ToListAsync();
        }

        [Route("api/Animals/{id}")]
        [HttpGet]
        public async Task<ActionResult<AnimalDetailViewModel>> GetById(int id)
        {
            var animal = await _context.Animals.FindAsync(id);

            if (animal == null)
            {
                return NotFound();
            }

            return new AnimalDetailViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                Species = animal.Species,
                GenderString = animal.Gender.ToString(),
                BirthDate = animal.BirthDate,
                Description = animal.Description,
                PhotoPath = animal.PhotoPath
            };

        }

        [Route("/api/Animals/CreateAnimal")]
        [HttpPost]
        public async Task<ActionResult<AnimalDto>> Create([FromBody] AnimalDetailDto animalDto)
        {
            var animal = new Animal
            {
                Name = animalDto.Name,
                Species = animalDto.Species,
                Gender = animalDto.Gender,
                BirthDate = animalDto.BirthDate,
                Description = animalDto.Description,
                PhotoPath = animalDto.PhotoPath
            };

            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();

            return Ok(animal.Id);
        }

        [Route("api/Animals/UploadImages")]
        [HttpPost]
        public async Task<IActionResult> UploadImages(IFormFile uploadFile, int animalId)
        {
            string webRootPath = _env.WebRootPath;

            if (uploadFile == null || uploadFile.Length == 0)
            {
                return BadRequest("Файл не выбран или пустой.");
            }

            string uploadsFolder = Path.Combine(webRootPath, "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            string uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(uploadFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            string relativePath = "/" + Path.Combine("images", uniqueFileName).Replace("\\", "/");

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await uploadFile.CopyToAsync(fileStream);
            }

            var animal = await _context.Animals.FindAsync(animalId);
            if (animal != null)
            {
                animal.PhotoPath = relativePath;
                await _context.SaveChangesAsync();
            }

            return Ok(relativePath);

        }
    }
}