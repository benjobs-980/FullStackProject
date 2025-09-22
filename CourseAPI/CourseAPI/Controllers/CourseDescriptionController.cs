using CourseAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CourseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseDescriptionController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCourses()
        {
            var courses = System.IO.File.ReadAllText("courseDescriptions.json");
            return Content(courses, "application/json");
        }
    }
}
