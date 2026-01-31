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
        private readonly IEmailService _emailService;

        public AuthenticationService(
            FinAIDbContext context,
            ILogger<AuthenticationService> logger,
            IJwtService jwtService,
            IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _jwtService = jwtService;
            _emailService = emailService;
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
        public async Task<bool> GenerateResetTokenAsync(string email)
        {
            // 1. Tìm user theo email
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            // 2. Tạo token và thời hạn (1 giờ)
            user.ResetPasswordToken = Guid.NewGuid().ToString();
            user.ResetPasswordExpiry = DateTime.UtcNow.AddHours(1);
            await _context.SaveChangesAsync();

            // 3. Tạo đường dẫn Reset mật khẩu (Đúng với ResetPassController của bạn)
            // Lưu ý: Thay 7155 bằng Port dự án của bạn đang chạy
            // Sửa đường dẫn cho khớp với ResetPassController bạn vừa gửi
            var resetLink = $"https://localhost:7110/Authentication/ResetPassword?token={user.ResetPasswordToken}&email={user.Email}";

            // 4. Nội dung Email HTML
            string emailContent = $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #eee; padding: 20px;'>
            <h2 style='color: #2d89ef;'>Khôi phục mật khẩu FinAI</h2>
            <p>Chào <b>{user.FirstName}</b>,</p>
            <p>Bạn đã yêu cầu đặt lại mật khẩu. Vui lòng nhấn vào nút bên dưới để thực hiện:</p>
            <div style='text-align: center; margin: 30px 0;'>
                <a href='{resetLink}' style='background-color: #2d89ef; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold;'>ĐẶT LẠI MẬT KHẨU</a>
            </div>
            <p style='color: #ff0000; font-size: 13px;'>* Lưu ý: Liên kết này sẽ hết hạn sau 60 phút.</p>
            <p>Nếu bạn không gửi yêu cầu này, vui lòng bỏ qua email.</p>
        </div>";

            // 5. Gửi email thực tế thông qua EmailService đã inject
            try
            {
                await _emailService.SendEmailAsync(user.Email, "Yêu cầu khôi phục mật khẩu - FinAI", emailContent);
                return true;
            }
            catch
            {
                // Nếu lỗi gửi mail thì trả về false
                return false;
            }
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