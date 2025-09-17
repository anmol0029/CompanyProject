using Company.Application.DTOs;

namespace Company.Application.Interfaces.Services;

public interface IEmailService
{
    Task SendEmailAsync(EmailDto dto);
}