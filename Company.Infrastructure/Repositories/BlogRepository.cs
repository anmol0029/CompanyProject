using Company.Application.Interfaces.Repositories;
using Company.Domain.Entities;
using Company.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Company.Infrastructure.Repositories;

public class BlogRepository : IBlogRepository
{
    private readonly ApplicationDbContext _context;
    public BlogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Blog?> GetByIdAsync(int id)
    {
       return await _context.Blogs.Include(b => b.Employee).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IEnumerable<Blog>> GetAllAsync()
    {
       return await _context.Blogs.Include(b => b.Employee).ToListAsync();
    }

    public async Task<IEnumerable<Blog>> GetByEmployeeIdAsync(int employeeId)
    {
       return await _context.Blogs.Where(b => b.EmployeeId == employeeId).ToListAsync();
    }

    public async Task AddAsync(Blog blog)
    {
        await _context.AddAsync(blog);
    }

    public void Update(Blog blog)
    {
        _context.Update(blog);
    }

    public void Delete(Blog blog)
    {
        _context.Remove(blog);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
