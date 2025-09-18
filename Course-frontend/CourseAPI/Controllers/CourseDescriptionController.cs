using CourseAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseDescriptionController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly string _filePath;

        public CourseDescriptionController(IWebHostEnvironment env)
        {
            _env = env;

            // Use WebRootPath if available, otherwise fallback
            var rootPath = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");

            // Ensure the folder exists
            if (!Directory.Exists(rootPath))
            {
                Directory.CreateDirectory(rootPath);
            }

            _filePath = Path.Combine(rootPath, "courseDescriptions.json");

        }
        // ✅ Get all descriptions Get EndPoint
        [HttpGet]
        public IActionResult GetAll()
        {
            if (!System.IO.File.Exists(_filePath)) return Ok(new List<CourseDescription>());

            var jsonData = System.IO.File.ReadAllText(_filePath);
            var descriptions = JsonSerializer.Deserialize<List<CourseDescription>>(jsonData);
            return Ok(descriptions);
        }


        // Get based on ID EndPoint
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            if (!System.IO.File.Exists(_filePath))
                return NotFound();

            var jsonData = System.IO.File.ReadAllText(_filePath);

            // ✅ Ensure non-null list
            var descriptions = JsonSerializer.Deserialize<List<CourseDescription>>(jsonData)
                               ?? new List<CourseDescription>();

            var course = descriptions.FirstOrDefault(d => d.Id == id);
            if (course == null)
                return NotFound();

            return Ok(course);
        }

        // Add EndPoint
        [HttpPost]
        public IActionResult Add([FromBody] CourseDescription newDesc)
        {
            List<CourseDescription> descriptions = new();

            if (System.IO.File.Exists(_filePath))
            {
                var jsonData = System.IO.File.ReadAllText(_filePath);
                descriptions = JsonSerializer.Deserialize<List<CourseDescription>>(jsonData)
                               ?? new List<CourseDescription>();
            }

            // Prevent duplicate IDs
            if (descriptions.Any(d => d.Id == newDesc.Id))
            {
                return Conflict($"A course description with Id {newDesc.Id} already exists. Use PUT to update.");
            }

            // Add new
            descriptions.Add(newDesc);

            var updatedJson = JsonSerializer.Serialize(descriptions, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, updatedJson);

            return CreatedAtAction(nameof(Get), new { id = newDesc.Id }, newDesc);
        }


        // Update EndPoint
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CourseDescription updatedDesc)
        {
            if (!System.IO.File.Exists(_filePath))
                return NotFound("No descriptions file found.");

            var jsonData = System.IO.File.ReadAllText(_filePath);
            var descriptions = JsonSerializer.Deserialize<List<CourseDescription>>(jsonData)
                               ?? new List<CourseDescription>();

            var existing = descriptions.FirstOrDefault(d => d.Id == id);
            if (existing == null)
                return NotFound($"Course description with Id {id} not found.");

            // ✅ Update only the LongDescription
            existing.LongDescription = updatedDesc.LongDescription;

            var updatedJson = JsonSerializer.Serialize(descriptions, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, updatedJson);

            return Ok(existing);
        }

        // Delete EndPoint
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!System.IO.File.Exists(_filePath))
                return NotFound("No descriptions file found.");

            var jsonData = System.IO.File.ReadAllText(_filePath);
            var descriptions = JsonSerializer.Deserialize<List<CourseDescription>>(jsonData)
                               ?? new List<CourseDescription>();

            var existing = descriptions.FirstOrDefault(d => d.Id == id);
            if (existing == null)
                return NotFound($"Course description with Id {id} not found.");

            // ✅ Remove the description
            descriptions.Remove(existing);

            var updatedJson = JsonSerializer.Serialize(descriptions, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, updatedJson);

            return Ok($"Course description with Id {id} deleted successfully.");
        }

    }
}
