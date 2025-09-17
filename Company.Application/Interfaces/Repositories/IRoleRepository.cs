using Company.Domain.Entities;

namespace Company.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int id);
    Task<IEnumerable<Role>> GetAllAsync();
    Task<IEnumerable<Role>> GetByEmployeeIdAsync(int employeeId);
    Task AddAsync(Role role);
    void Update(Role role);
    void Delete(Role role);
    Task SaveChangesAsync();
}