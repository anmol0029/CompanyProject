using Company.Domain.Entities;

namespace Company.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByResetTokenAsync(string token);
    Task AddAsync(Employee employee);
    void Update(Employee employee);
    Task SaveChangesAsync();
}