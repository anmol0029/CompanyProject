using Company.Application.Interfaces.Repositories;
using Company.Domain.Entities;
using Company.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Company.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> GetByEmailAsync(string email)
    {
       return await _context.Employees.Include(e => e.Roles).FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
       return await _context.Employees.Include(e => e.Roles).FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Employee?> GetByResetTokenAsync(string token)
    {
       return await _context.Employees.FirstOrDefaultAsync(e => e.ResetCode == token);
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
    }

    public void Update(Employee employee)
    {
        _context.Employees.Update(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}