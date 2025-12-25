using FinAI.Infrastructure.Models;
using FinAI.ViewModels;

namespace Services
{
    public interface IAuthenticationService
    {
        Task<(bool Success, string Message, User? User)> LoginAsync(LoginViewModel model);
        Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterViewModel model);
        Task LogoutAsync();
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByPhoneAsync(string phone);
        Task<User?> GetUserByIdAsync(int userId);
        bool VerifyPassword(string password, string passwordHash);
        string HashPassword(string password);
    }
}