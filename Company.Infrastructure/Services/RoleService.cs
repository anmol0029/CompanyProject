using Company.Application.DTOs;
using Company.Application.Interfaces.Repositories;
using Company.Application.Interfaces.Services;
using Company.Domain.Entities;

namespace Company.Infrastructure.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepo;
    public RoleService(IRoleRepository roleRepo)
    {
        _roleRepo = roleRepo;
    }

    public async Task<RoleDto> CreateAsync(RoleDto dto)
    {
        var role = new Role { Name = dto.RoleName, EmployeeId = dto.EmployeeId };
        await _roleRepo.AddAsync(role);
        await _roleRepo.SaveChangesAsync();
        dto.Id = role.Id;
        return dto;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync() =>
        (await _roleRepo.GetAllAsync()).Select(r => new RoleDto { Id = r.Id, RoleName = r.Name, EmployeeId = r.EmployeeId });

    public async Task<RoleDto?> GetByIdAsync(int id)
    {
        var r = await _roleRepo.GetByIdAsync(id);
        if (r == null) return null;
        return new RoleDto { Id = r.Id, RoleName = r.Name, EmployeeId = r.EmployeeId };
    }

    public async Task<IEnumerable<RoleDto>> GetByEmployeeIdAsync(int employeeId) =>
        (await _roleRepo.GetByEmployeeIdAsync(employeeId)).Select(r => new RoleDto { Id = r.Id, RoleName = r.Name, EmployeeId = r.EmployeeId });

    public async Task<RoleDto> UpdateAsync(int id, RoleDto dto)
    {
        var role = await _roleRepo.GetByIdAsync(id) ?? throw new Exception("Role not found");
        role.Name = dto.RoleName;
        _roleRepo.Update(role);
        await _roleRepo.SaveChangesAsync();
        return dto;
    }

    public async Task DeleteAsync(int id)
    {
        var role = await _roleRepo.GetByIdAsync(id) ?? throw new Exception("Role not found");
        _roleRepo.Delete(role);
        await _roleRepo.SaveChangesAsync();
    }
}
