using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace FinAI.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly FinAIDbContext _context;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IJwtService _jwtService;
        private readonly PasswordHasher<User> _passwordHasher = new();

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

                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, model.Password
);

                if (result == PasswordVerificationResult.Failed)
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
                        RoleId = user.RoleId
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
                var defaultRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "User");
                if (defaultRole == null)
                {
                    return new AuthResponseViewModel { Success = false, Message = "Lỗi hệ thống: Không tìm thấy quyền mặc định." };
                }

                var newUser = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender,
                    DateOfBirth = DateOnly.FromDateTime(model.DateOfBirth),
                    RoleId = defaultRole.RoleId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = false
                };

                newUser.PasswordHash = _passwordHasher.HashPassword(newUser, model.Password);

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                // load role để trả về client
                await _context.Entry(newUser).Reference(u => u.Role).LoadAsync();

                _logger.LogInformation("Loading role for user");
                await _context.Entry(newUser).Reference(u => u.Role).LoadAsync();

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

                var newAccessToken = _jwtService.GenerateAccessToken(storedToken.User);
                var newRefreshToken = _jwtService.GenerateRefreshToken();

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

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }
        public string HashPassword(string password)
        {
            var hasher = new PasswordHasher<User>();
            // Hàm này sẽ tạo ra chuỗi hash an toàn bắt đầu bằng AQAAAA...
            return hasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var hasher = new PasswordHasher<User>();
            // So sánh mật khẩu người dùng nhập với chuỗi đã mã hóa trong database
            var result = hasher.VerifyHashedPassword(null!, passwordHash, password);
            return result != PasswordVerificationResult.Failed;
        }
    }
}