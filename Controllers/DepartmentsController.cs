using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeMasterDetails.Server.Models;

namespace EmployeeMasterDetails.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public DepartmentsController(EmployeeDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetDepartments()
        {
            return await _context.Departments
                .Include(d => d.Employees)
                .Select(d => new {
                    d.DepartmentID,
                    d.DepartmentName,
                    Employees = d.Employees.Select(e => new {
                        e.EmployeeID,
                        e.EmployeeName,
                        e.EmployeeCode,
                        e.Position,
                        e.Salary,
                        e.JoiningDate,
                        e.ImagePath,
                        e.IsPermanent
                    }).ToList()
                })
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(m => m.DepartmentID == id);

            if (department == null) return NotFound();
            return department;
        }

        
        [HttpPost]
        public async Task<ActionResult<Department>> PostDepartment(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetDepartment", new { id = department.DepartmentID }, department);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepartment(int id, Department department)
        {
            if (id != department.DepartmentID) return BadRequest();

            var existingDepartment = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.DepartmentID == id);

            if (existingDepartment == null) return NotFound();

           
            existingDepartment.DepartmentName = department.DepartmentName;

            
            _context.Employees.RemoveRange(existingDepartment.Employees);

            if (department.Employees != null)
            {
                foreach (var emp in department.Employees)
                {
                    existingDepartment.Employees.Add(emp);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartmentExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.DepartmentID == id);

            if (department == null) return NotFound();

            _context.Employees.RemoveRange(department.Employees);
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DepartmentExists(int id)
        {
            return _context.Departments.Any(e => e.DepartmentID == id);
        }
    }
}