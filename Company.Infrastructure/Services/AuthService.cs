using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Company.Application.DTOs;
using Company.Application.DTOs.Auth;
using Company.Application.Interfaces.Repositories;
using Company.Application.Interfaces.Services;
using Company.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Company.Infrastructure.Services;

public class AuthService : IAuthService
    {
        private readonly IEmployeeRepository _employeeRepo;
        private readonly IRoleRepository _roleRepo;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;
        

        public AuthService(
            IEmployeeRepository employeeRepo,
            IRoleRepository roleRepo,
            IEmailService emailService,
            IConfiguration config)
        {
            _employeeRepo = employeeRepo;
            _roleRepo = roleRepo;
            _emailService = emailService;
            _config = config;
            
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existing = await _employeeRepo.GetByEmailAsync(dto.Email);
            if (existing != null) throw new Exception("Email already exists");

            var employee = new Employee
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _employeeRepo.AddAsync(employee);
            await _employeeRepo.SaveChangesAsync();

           
            var role = new Role { Name = "User", EmployeeId = employee.Id };
            await _roleRepo.AddAsync(role);
            await _roleRepo.SaveChangesAsync();

            
            await _emailService.SendEmailAsync(new EmailDto
            {
                To = employee.Email,
                Subject = "Welcome to Company",
                Body = $"Hello {employee.FullName},<br/>Your account has been created."
            });
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var employee = await _employeeRepo.GetByEmailAsync(dto.Email);
            if (employee == null || !BCrypt.Net.BCrypt.Verify(dto.Password, employee.PasswordHash))
                throw new Exception("Invalid credentials");

           
            var roleName = employee.Roles.FirstOrDefault()?.Name ?? "User";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.FullName),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Role, roleName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task ChangePasswordAsync(ChangePasswordDto dto, int userIdFromToken)
        {
            if (dto.UserId != userIdFromToken) throw new Exception("Unauthorized");

            var employee = await _employeeRepo.GetByIdAsync(dto.UserId);
            if (employee == null) throw new Exception("User not found");

            if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, employee.PasswordHash))
                throw new Exception("Old password incorrect");

            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Exception("New & confirm do not match");

            employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            _employeeRepo.Update(employee);
            await _employeeRepo.SaveChangesAsync();

            await _emailService.SendEmailAsync(new EmailDto
            {
                To = employee.Email,
                Subject = "Password Changed",
                Body = "Your password was changed successfully."
            });
        }

        
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var employee = await _employeeRepo.GetByEmailAsync(dto.Email);
            if (employee == null) throw new Exception("Email not found");

            var code = new Random().Next(100000, 999999).ToString();
            employee.ResetCode = code;
            employee.ResetCodeExpiry = DateTime.UtcNow.AddMinutes(10);

            _employeeRepo.Update(employee);
            await _employeeRepo.SaveChangesAsync();

            await _emailService.SendEmailAsync(new EmailDto
            {
                To = employee.Email,
                Subject = "Password Reset Code",
                Body = $"Your password reset code is <b>{code}</b>. Expires in 10 minutes."
            });
        }

        public async Task<bool> VerifyResetCodeAsync(VerifyResetCodeDto dto)
        {
            var employee = await _employeeRepo.GetByEmailAsync(dto.Email);
            if (employee == null) return false;
            if (employee.ResetCode != dto.Code) return false;
            if (employee.ResetCodeExpiry == null || employee.ResetCodeExpiry < DateTime.UtcNow) return false;
            return true;
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var employee = await _employeeRepo.GetByEmailAsync(dto.Email);
            if (employee == null) throw new Exception("Email not found");

            if (employee.ResetCode != dto.Code || employee.ResetCodeExpiry == null || employee.ResetCodeExpiry < DateTime.UtcNow)
                throw new Exception("Invalid or expired code");

            employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            employee.ResetCode = null;
            employee.ResetCodeExpiry = null;

            _employeeRepo.Update(employee);
            await _employeeRepo.SaveChangesAsync();

            await _emailService.SendEmailAsync(new EmailDto
            {
                To = employee.Email,
                Subject = "Password Reset Successful",
                Body = "Your password has been reset successfully."
            });
        }

       
    }
    