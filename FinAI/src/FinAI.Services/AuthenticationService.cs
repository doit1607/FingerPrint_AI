using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace FinAI.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IJwtService _jwtService;

        public AuthenticationService(
            FinAIDbContext context,
            ILogger<AuthenticationService> logger,
            IJwtService jwtService)
        {
            _context = context;
            _logger = logger;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseViewModel> LoginAsync(LoginViewModel model)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u =>
                        u.Email == model.Username ||
                        u.PhoneNumber == model.Username);

                if (user == null)
                {
                    return new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Email hoặc số điện thoại không tồn tại"
                    };
                }

                if (!VerifyPassword(model.Password, user.PasswordHash ?? ""))
                {
                    return new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Mật khẩu không chính xác"
                    };
                }

                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshToken = _jwtService.GenerateRefreshToken();
                await _jwtService.SaveRefreshTokenAsync(user.UserId, refreshToken);

                return new AuthResponseViewModel
                {
                    Success = true,
                    Message = "Đăng nhập thành công",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = new UserInfoViewModel
                    {
                        UserId = user.UserId,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role?.RoleName ?? "Customer",
                        RoleId = user.Role?.RoleId ?? 2
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return new AuthResponseViewModel
                {
                    Success = false,
                    Message = "Đã xảy ra lỗi khi đăng nhập"
                };
            }
        }

        /// <summary>
        /// ✅ FIX: Convert DateTime → DateOnly cho DateOfBirth
        /// </summary>
        public async Task<AuthResponseViewModel> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                _logger.LogInformation("Starting registration for email: {Email}", model.Email);

                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    _logger.LogWarning("Email already exists: {Email}", model.Email);
                    return new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Email đã được sử dụng"
                    };
                }

                if (await _context.Users.AnyAsync(u => u.PhoneNumber == model.PhoneNumber))
                {
                    _logger.LogWarning("Phone number already exists: {Phone}", model.PhoneNumber);
                    return new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Số điện thoại đã được sử dụng"
                    };
                }

                var newUser = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender,
                    // ✅ FIX: Convert DateTime → DateOnly (không nullable)
                    DateOfBirth = DateOnly.FromDateTime(model.DateOfBirth),
                    PasswordHash = HashPassword(model.Password),
                    RoleId = 2, // Default to Customer role
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = false
                };

                _logger.LogInformation("Adding new user to context");
                _context.Users.Add(newUser);

                _logger.LogInformation("Saving changes to database");
                await _context.SaveChangesAsync();

                _logger.LogInformation("Loading role for user");
                await _context.Entry(newUser).Reference(u => u.Role).LoadAsync();

                // Generate tokens for auto-login
                var accessToken = _jwtService.GenerateAccessToken(newUser);
                var refreshToken = _jwtService.GenerateRefreshToken();
                await _jwtService.SaveRefreshTokenAsync(newUser.UserId, refreshToken);

                _logger.LogInformation("Registration successful for email: {Email}", model.Email);
                return new AuthResponseViewModel
                {
                    Success = true,
                    Message = "Đăng ký thành công",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = new UserInfoViewModel
                    {
                        UserId = newUser.UserId,
                        Email = newUser.Email,
                        FirstName = newUser.FirstName,
                        LastName = newUser.LastName,
                        Role = newUser.Role?.RoleName ?? "Customer"
                    }
                };
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "Database error during registration. Inner exception: {InnerException}", dbEx.InnerException?.Message);
                return new AuthResponseViewModel
                {
                    Success = false,
                    Message = $"Lỗi database: {dbEx.InnerException?.Message ?? dbEx.Message}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration");
                return new AuthResponseViewModel
                {
                    Success = false,
                    Message = $"Đã xảy ra lỗi: {ex.Message}"
                };
            }
        }

        public async Task<AuthResponseViewModel> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var storedToken = await _jwtService.GetRefreshTokenAsync(refreshToken);

                if (storedToken == null)
                {
                    return new AuthResponseViewModel
                    {
                        Success = false,
                        Message = "Token không hợp lệ hoặc đã hết hạn"
                    };
                }

                // Generate new tokens
                var newAccessToken = _jwtService.GenerateAccessToken(storedToken.User);
                var newRefreshToken = _jwtService.GenerateRefreshToken();

                // Revoke old token and save new one
                await _jwtService.RevokeRefreshTokenAsync(refreshToken);
                await _jwtService.SaveRefreshTokenAsync(storedToken.UserId, newRefreshToken);

                return new AuthResponseViewModel
                {
                    Success = true,
                    Message = "Token đã được làm mới",
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = new UserInfoViewModel
                    {
                        UserId = storedToken.User.UserId,
                        Email = storedToken.User.Email,
                        FirstName = storedToken.User.FirstName,
                        LastName = storedToken.User.LastName,
                        Role = storedToken.User.Role?.RoleName ?? "Customer"
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return new AuthResponseViewModel
                {
                    Success = false,
                    Message = "Đã xảy ra lỗi khi làm mới token"
                };
            }
        }

        public async Task LogoutAsync(string refreshToken)
        {
            try
            {
                await _jwtService.RevokeRefreshTokenAsync(refreshToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByPhoneAsync(string phone)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.PhoneNumber == phone);
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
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