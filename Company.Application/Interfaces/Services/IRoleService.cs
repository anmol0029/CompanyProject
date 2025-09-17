using Company.Application.DTOs;

namespace Company.Application.Interfaces.Services;

public interface IRoleService
{
    Task<RoleDto> CreateAsync(RoleDto dto);
    Task<IEnumerable<RoleDto>> GetAllAsync();
    Task<RoleDto?> GetByIdAsync(int id);
    Task<IEnumerable<RoleDto>> GetByEmployeeIdAsync(int employeeId);
    Task<RoleDto> UpdateAsync(int id, RoleDto dto);
    Task DeleteAsync(int id);
}