using Company.Application.DTOs;
using Company.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class RoleController : ControllerBase
{
    private readonly IRoleService _role;
    public RoleController(IRoleService role)
    {
        _role = role;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(RoleDto dto)
    {
        return Ok(await _role.CreateAsync(dto));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _role.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _role.GetByIdAsync(id));
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployee(int employeeId)
    {
        return Ok(await _role.GetByEmployeeIdAsync(employeeId));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RoleDto dto)
    {
        return Ok(await _role.UpdateAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _role.DeleteAsync(id);
        return Ok("Deleted");
    }
}
