using Microsoft.AspNetCore.Mvc;
namespace CollegeManagementSystem.Controllers
{
    [Route("api/student")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private static List<Models.Student> students = new List<Models.Student>
        {
            new Models.Student { Id = 1, Name = "Ram", DateOfBirth = new DateTime(2000, 5, 15), Course = "Computer Science" },
            new Models.Student { Id = 2, Name = "Shyam", DateOfBirth = new DateTime(1999, 8, 22), Course = "Mathematics" },
            new Models.Student { Id = 3, Name = "Hari", DateOfBirth = new DateTime(2001, 3, 10), Course = "Physics" }
        };

        [HttpGet("getall")]
        public IActionResult Get()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }
    }
}