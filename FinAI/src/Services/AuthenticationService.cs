using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(FinAIDbContext context, ILogger<AuthenticationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(bool Success, string Message, User? User)> LoginAsync(LoginViewModel model)
        {
            try
            {
                var email = (model.Email ?? string.Empty).Trim();
                _logger.LogInformation("Login attempt for email: {Email}", email);

                // Tìm user theo Email
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    _logger.LogInformation("Login failed: user not found for email {Email}", email);
                    return (false, "Email không tồn tại", null);
                }

                _logger.LogInformation("User found (Id={UserId}) — checking password", user.UserId);

                // Kiểm tra mật khẩu
                var passwordMatches = VerifyPassword(model.Password, user.PasswordHash ?? string.Empty);
                _logger.LogInformation("Password verification for user {UserId}: {Result}", user.UserId, passwordMatches);

                if (!passwordMatches)
                {
                    return (false, "Mật khẩu không chính xác", null);
                }

                _logger.LogInformation("Login successful for user {UserId}", user.UserId);
                return (true, "Đăng nhập thành công", user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return (false, "Đã xảy ra lỗi khi đăng nhập", null);
            }
        }

        public async Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                _logger.LogInformation("Starting registration for email: {Email}", model.Email);

                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    _logger.LogWarning("Email already exists: {Email}", model.Email);
                    return (false, "Email đã được sử dụng", null);
                }

                if (await _context.Users.AnyAsync(u => u.PhoneNumber == model.PhoneNumber))
                {
                    _logger.LogWarning("Phone number already exists: {Phone}", model.PhoneNumber);
                    return (false, "Số điện thoại đã được sử dụng", null);
                }

                var newUser = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender,
                    DateOfBirth = model.DateOfBirth,
                    PasswordHash = HashPassword(model.Password),
                    RoleId = 2,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now, // ✅ Thêm này
                    IsActive = true,          // ✅ Thêm này
                    EmailConfirmed = false    // ✅ Thêm này
                };

                _logger.LogInformation("Adding new user to context");
                _context.Users.Add(newUser);
                
                _logger.LogInformation("Saving changes to database");
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Loading role for user");
                await _context.Entry(newUser).Reference(u => u.Role).LoadAsync();

                _logger.LogInformation("Registration successful for email: {Email}", model.Email);
                return (true, "Đăng ký thành công", newUser);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error during registration. Inner exception: {InnerException}", dbEx.InnerException?.Message);
                return (false, $"Lỗi database: {dbEx.InnerException?.Message ?? dbEx.Message}", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration");
                return (false, $"Đã xảy ra lỗi: {ex.Message}", null);
            }
        }

        public Task LogoutAsync() => Task.CompletedTask;

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByPhoneAsync(string phone)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            return HashPassword(password) == passwordHash;
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}