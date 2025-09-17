using Company.Domain.Entities;
using Company.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company.API.Controllers;


    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees = await _context.Employees
                .Include(e => e.Roles)   
                .Include(e => e.Blogs)   
                .ToListAsync();

            return Ok(employees);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Roles)
                .Include(e => e.Blogs)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee employee)
        {
            if (id != employee.Id)
                return BadRequest();

            _context.Entry(employee).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        
        [HttpPost("{id}/add-role/{roleId}")]
        public async Task<IActionResult> AddRoleToEmployee(int id, int roleId)
        {
            var employee = await _context.Employees
                .Include(e => e.Roles)
                .FirstOrDefaultAsync(e => e.Id == id);

            var role = await _context.Roles.FindAsync(roleId);

            if (employee == null || role == null)
                return NotFound();

            if (!employee.Roles.Contains(role))
                employee.Roles.Add(role);

            await _context.SaveChangesAsync();

            return Ok(employee);
        }

        
        [HttpPost("{id}/add-blog")]
        public async Task<IActionResult> AddBlogToEmployee(int id, [FromBody] Blog blog)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            blog.EmployeeId = employee.Id;
            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();

            return Ok(blog);
        }
    }

