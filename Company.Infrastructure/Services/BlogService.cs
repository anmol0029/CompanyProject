using Company.Application.DTOs;
using Company.Application.Interfaces.Repositories;
using Company.Application.Interfaces.Services;
using Company.Domain.Entities;

namespace Company.Infrastructure.Services;

public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogRepo;
        private readonly IEmployeeRepository _employeeRepo;

        public BlogService(IBlogRepository blogRepo, IEmployeeRepository employeeRepo)
        {
            _blogRepo = blogRepo;
            _employeeRepo = employeeRepo;
        }

        public async Task<IEnumerable<BlogDto>> GetAllAsync()
        {
            var blogs = await _blogRepo.GetAllAsync();
            return blogs.Select(b => new BlogDto { Title = b.Title, Content = b.Content });
        }

        public async Task<BlogDto> GetByIdAsync(int id)
        {
            var blog = await _blogRepo.GetByIdAsync(id);
            if (blog == null) throw new Exception("Blog not found");
            return new BlogDto { Title = blog.Title, Content = blog.Content };
        }

        public async Task<IEnumerable<BlogDto>> GetByEmployeeIdAsync(int employeeId)
        {
            var blogs = await _blogRepo.GetByEmployeeIdAsync(employeeId);
            return blogs.Select(b => new BlogDto { Title = b.Title, Content = b.Content });
        }

        public async Task AddAsync(BlogDto dto, int employeeId)
        {
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null) throw new Exception("Invalid employee");

            var blog = new Blog
            {
                Title = dto.Title,
                Content = dto.Content,
                EmployeeId = employeeId
            };

            await _blogRepo.AddAsync(blog);
            await _blogRepo.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, BlogDto dto, int employeeId)
        {
            var blog = await _blogRepo.GetByIdAsync(id);
            if (blog == null || blog.EmployeeId != employeeId)
                throw new Exception("Not authorized to edit this blog");

            blog.Title = dto.Title;
            blog.Content = dto.Content;

            _blogRepo.Update(blog);
            await _blogRepo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, int employeeId)
        {
            var blog = await _blogRepo.GetByIdAsync(id);
            if (blog == null || blog.EmployeeId != employeeId)
                throw new Exception("Not authorized to delete this blog");

            _blogRepo.Delete(blog);
            await _blogRepo.SaveChangesAsync();
        }
    }
