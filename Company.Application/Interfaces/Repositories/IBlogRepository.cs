using Company.Domain.Entities;

namespace Company.Application.Interfaces.Repositories;

public interface IBlogRepository
{
    Task<Blog?> GetByIdAsync(int id);
    Task<IEnumerable<Blog>> GetAllAsync();
    Task<IEnumerable<Blog>> GetByEmployeeIdAsync(int employeeId);
    Task AddAsync(Blog blog);
    void Update(Blog blog);
    void Delete(Blog blog);
    Task SaveChangesAsync();
}