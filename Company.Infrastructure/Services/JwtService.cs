using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Company.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Company.Infrastructure.Services;

public class JwtService
{
    private readonly string _secretKey;

    public JwtService(string secretKey)
    {
        _secretKey=secretKey;
    }

    public string GenrateToken(Employee employee)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key=Encoding.ASCII.GetBytes(_secretKey);
        var claims = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Email, employee.Email),
            new Claim(ClaimTypes.Role, employee.FullName)
        });
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = claims,
            Expires = DateTime.UtcNow.AddDays(2),
            SigningCredentials =
                new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}