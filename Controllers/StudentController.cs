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

        [HttpPost("add")]
        public IActionResult Post([FromBody] Models.Student student)
        {
            if (student == null)
            {
                return BadRequest("Invalid student data");
            }
            student.Id = students.Max(s => s.Id) + 1; // Auto-increment ID
            students.Add(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        [HttpPut("update/{id}")]
        public IActionResult Put(int id, [FromBody] Models.Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            student.Name = updatedStudent.Name;
            student.DateOfBirth = updatedStudent.DateOfBirth;
            student.Course = updatedStudent.Course;
            return NoContent();
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound("Student not found");
            }
            students.Remove(student);
            return NoContent();
        }
    }
}