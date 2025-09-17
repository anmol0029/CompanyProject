using Company.Application.DTOs.Auth;

namespace Company.Application.Interfaces.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterDto dto);
    Task<string> LoginAsync(LoginDto dto);
    Task ChangePasswordAsync(ChangePasswordDto dto, int userIdFromToken);
    
    Task ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<bool> VerifyResetCodeAsync(VerifyResetCodeDto dto);
    Task ResetPasswordAsync(ResetPasswordDto dto);

}