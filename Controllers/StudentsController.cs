using Microsoft.AspNetCore.Mvc;
using StudentLoggingAPI.Models;

namespace StudentLoggingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "IT" },
            new Student { Id = 2, Name = "Priya", Department = "CSE" },
            new Student { Id = 3, Name = "Karthik", Department = "ECE" }
        };

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            _logger.LogInformation("Retrieved all student records. Total count: {Count}", students.Count);

            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id);

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error occurred while retrieving student with ID {StudentId}",
                    id);

                return StatusCode(500, "An unexpected error occurred");
            }
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            _logger.LogInformation(
                "New student added. Student ID: {StudentId}, Name: {StudentName}",
                student.Id,
                student.Name);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Cannot delete student. Student ID {StudentId} not found",
                    id);

                return NotFound("Student not found");
            }

            students.Remove(student);

            _logger.LogInformation(
                "Student with ID {StudentId} deleted successfully",
                id);

            return Ok("Student deleted successfully");
        }
    }
}