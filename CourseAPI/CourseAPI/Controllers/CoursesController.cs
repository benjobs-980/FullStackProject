using CourseAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        //GET: api/courses
        public IActionResult GetCourses() 
        {
            var courses = _context.Courses.ToList();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        //GET: api/courses/5
        public IActionResult GetCourses(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        public IActionResult AddCourse([FromBody] Course course)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            _context.Courses.Add(course);
            _context.SaveChanges();
            return Ok();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, [FromBody] Course course)
        {
            var existingCourse = _context.Courses.Find(id);
            if (existingCourse == null) return NotFound();
            existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.Price = course.Price;
            existingCourse.DurationInHours = course.DurationInHours;
            _context.SaveChanges();
            return Ok(existingCourse);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound();  
            _context.Courses.Remove(course);    
            _context.SaveChanges();
            return NoContent();
        }
    }

}
