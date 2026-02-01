using FinAI.Infrastructure.Models;
using FinAI.ViewModels;

namespace FinAI.Services
{
    public interface IAuthenticationService
    {
        Task<AuthResponseViewModel> LoginAsync(LoginViewModel model);
        Task<AuthResponseViewModel> RegisterAsync(RegisterViewModel model);
        Task<AuthResponseViewModel> RefreshTokenAsync(string refreshToken);
        Task LogoutAsync(string refreshToken);
        Task<bool> GenerateResetTokenAsync(string email);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByPhoneAsync(string phone);
        Task<User?> GetUserByIdAsync(Guid userId);
        //bool VerifyPassword(string password, string passwordHash);
        //string HashPassword(string password);
    }
}