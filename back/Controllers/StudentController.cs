using demo_back.Data;
using demo_back.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demo_back.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        // GET ALL
        [HttpGet]
        public async Task<ActionResult<List<StudentDto>>> GetStudents()
        {
            var students = await _context.Students.ToListAsync();

            var result = students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Age = s.Age,
                Email = s.Email,
                MobileNumber = s.MobileNumber,
                City = s.City,
                Hobby = s.Hobby
            });

            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found" });

            var dto = new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Age = student.Age,
                Email = student.Email,
                MobileNumber = student.MobileNumber,
                City = student.City,
                Hobby = student.Hobby,
                Gender = student.Gender
            };

            return Ok(dto);
        }

        // CREATE
        [HttpPost]
        public async Task<ActionResult> CreateStudent(CreateStudentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _context.Students
                .AnyAsync(s => s.Email == dto.Email);

            if (exists)
                return BadRequest(new { message = "Email already exists" });

            var student = new Student
            {
                FullName = dto.FullName,
                Age = dto.Age,
                Gender = dto.Gender,
                Email = dto.Email,
                MobileNumber = dto.MobileNumber,
                City = dto.City,
                Hobby = dto.Hobby
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Student created successfully" });
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateStudent(int id, UpdateStudentDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { message = "ID mismatch" });

            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found" });

            student.FullName = dto.FullName;
            student.Age = dto.Age;
            student.Gender = dto.Gender;
            student.Email = dto.Email;
            student.MobileNumber = dto.MobileNumber;
            student.City = dto.City;
            student.Hobby = dto.Hobby;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Student updated successfully" });
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound(new { message = "Student not found" });

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Student deleted successfully" });
        }

        // CHECK EMAIL
        [HttpGet("check-email")]
        public async Task<ActionResult> CheckEmail(string email)
        {
            var exists = await _context.Students
                .AnyAsync(s => s.Email == email);

            return Ok(new { exists });
        }

        [HttpGet("filter")]
        public async Task<ActionResult<List<StudentDto>>> GetStudents(string? search, string? city)
        {
            var query = _context.Students.AsQueryable();

            // SEARCH by name
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.FullName.Contains(search));
            }

            // FILTER by city
            if (!string.IsNullOrEmpty(city))
            {
                query = query.Where(s => s.City == city);
            }

            var students = await query.ToListAsync();

            var result = students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Age = s.Age,
                Email = s.Email,
                MobileNumber = s.MobileNumber,
                City = s.City,
                Hobby = s.Hobby
            });

            return Ok(result);
        }
    }
}
