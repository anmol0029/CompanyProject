using Company.Application.DTOs;

namespace Company.Application.Interfaces.Services;

public interface IBlogService
{
    Task<IEnumerable<BlogDto>> GetAllAsync();
    Task<BlogDto> GetByIdAsync(int id);
    Task<IEnumerable<BlogDto>> GetByEmployeeIdAsync(int employeeId);
    Task AddAsync(BlogDto dto, int employeeId);
    Task UpdateAsync(int id, BlogDto dto, int employeeId);
    Task DeleteAsync(int id, int employeeId);
}