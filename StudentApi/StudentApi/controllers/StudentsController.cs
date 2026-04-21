using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    // Route: api/students
    [Route("api/[controller]")]
    [ApiController] // Enables automatic model validation and binding features.
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // DbContext is injected via constructor (DI).
        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ----------------------------------------------------
        // GET: api/students
        // Returns a list of all students.
        // ----------------------------------------------------
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            // ToListAsync executes SQL SELECT * FROM "Students"
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // ----------------------------------------------------
        // GET: api/students/{id}
        // Returns a single student by ID.
        // ----------------------------------------------------
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            // FindAsync searches by primary key (Id).
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                // 404 Not Found if the ID does not exist.
                return NotFound();
            }

            return Ok(student);
        }

        // ----------------------------------------------------
        // POST: api/students
        // Creates a new student.
        // Body: JSON representation of Student (without Id).
        // ----------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            // Add the new student entity to the DbContext.
            _context.Students.Add(student);

            // SaveChangesAsync generates INSERT SQL.
            await _context.SaveChangesAsync();

            // Returns 201 Created with a Location header pointing to GET by id.
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // ----------------------------------------------------
        // PUT: api/students/{id}
        // Updates an existing student.
        // Body: JSON representation of Student.
        // ----------------------------------------------------
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            // If route ID and body ID mismatch, return 400 BadRequest.
            if (id != student.Id)
            {
                return BadRequest("ID in route does not match ID in body.");
            }

            // Mark entity as modified so EF Core will generate UPDATE SQL.
            _context.Entry(student).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If no student exists with this ID, return 404.
                if (!StudentExists(id))
                {
                    return NotFound();
                }

                throw; // Otherwise, bubble up the exception.
            }

            // 204 No Content indicates success without a response body.
            return NoContent();
        }

        // ----------------------------------------------------
        // DELETE: api/students/{id}
        // Deletes an existing student.
        // ----------------------------------------------------
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            // Remove entity from DbContext and generate DELETE SQL.
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            // 204 No Content to indicate successful deletion.
            return NoContent();
        }

        // Helper method to check if a student exists by ID.
        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}