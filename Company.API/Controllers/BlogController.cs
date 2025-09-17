using System.Security.Claims;
using Company.Application.DTOs;
using Company.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Company.API.Controllers;


    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        private int GetEmployeeIdFromToken()
        {
           return  int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _blogService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Ok(await _blogService.GetByIdAsync(id));
            return NoContent();
        }

        [HttpGet("my-blogs")]
        public async Task<IActionResult> GetMyBlogs()
        {
            var employeeId = GetEmployeeIdFromToken();
            return Ok(await _blogService.GetByEmployeeIdAsync(employeeId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(BlogDto dto)
        {
            var employeeId = GetEmployeeIdFromToken();
            await _blogService.AddAsync(dto, employeeId);
            return Ok("Blog created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, BlogDto dto)
        {
            var employeeId = GetEmployeeIdFromToken();
            await _blogService.UpdateAsync(id, dto, employeeId);
            return Ok("Blog updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employeeId = GetEmployeeIdFromToken();
            await _blogService.DeleteAsync(id, employeeId);
            return Ok("Blog deleted");
        }
    }

