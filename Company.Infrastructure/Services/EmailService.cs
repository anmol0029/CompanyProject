using System.Net;
using System.Net.Mail;
using Company.Application.DTOs;
using Company.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace Company.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(EmailDto dto)
    {
        var host = _config["Email:SmtpHost"];
        var port = int.Parse(_config["Email:SmtpPort"]);
        var user = _config["Email:SmtpUser"];
        var pass = _config["Email:SmtpPass"];
        var from = _config["Email:From"];

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(user, pass),
            EnableSsl = true
        };

        var mail = new MailMessage(from, dto.To, dto.Subject, dto.Body) { IsBodyHtml = true };
        await client.SendMailAsync(mail);
    }
}