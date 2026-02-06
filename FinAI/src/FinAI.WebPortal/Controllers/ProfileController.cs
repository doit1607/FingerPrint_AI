using System.Security.Claims;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace FinAI.WebPortal.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly ITestService _testService;
        private readonly IEmailService _emailService;

        public ProfileController(FinAIDbContext context, ITestService testService, IEmailService emailService)
        {
            _context = context;
            _testService = testService;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Cách lấy ID an toàn nhất từ JWT
            var userIdString = User.FindFirst("UserId")?.Value
                              ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                // Nếu token lỗi hoặc hết hạn, ép logout
                Response.Cookies.Delete("AccessToken");
                Response.Cookies.Delete("RefreshToken");
                return RedirectToAction("Login", "Authentication");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound();

            var testHistory = await _testService.GetUserTestHistoryAsync(userId);

            // Get user's subscriptions
            var subscriptions = await _context.UserSubscriptions
                .Include(s => s.Service)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SubscribedAt)
                .ToListAsync();

            var viewModel = BuildProfilePageViewModel(user);
            viewModel.TestHistory = testHistory;
            ViewBag.Subscriptions = subscriptions;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfilePageViewModel model)
        {
            ModelState.Remove("ChangePassword.CurrentPassword");
            ModelState.Remove("ChangePassword.NewPassword");
            ModelState.Remove("ChangePassword.ConfirmPassword");

            if (!ModelState.IsValid)
            {
                await ReloadProfile(model);
                return View(model);
            }

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid currentUserId))
                return Unauthorized();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == currentUserId);
            if (user == null) return NotFound();

            var names = (model.Profile.FullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = names.Length > 0 ? names.First() : user.FirstName;
            user.LastName = names.Length > 1 ? string.Join(" ", names.Skip(1)) : user.LastName;

            user.PhoneNumber = model.Profile.PhoneNumber;

            user.DateOfBirth = model.Profile.DateOfBirth.HasValue
                ? DateOnly.FromDateTime(model.Profile.DateOfBirth.Value)
                : null;

            user.Gender = model.Profile.Gender;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfilePageViewModel model)
        {
            foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Profile") || k.StartsWith("TestHistory")).ToList())
            {
                ModelState.Remove(key);
            }

            if (!ModelState.IsValid)
            {
                await ReloadProfile(model);
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
            var user = await _context.Users.FindAsync(userId);
            var hasher = new PasswordHasher<User>();

            var verifyResult = hasher.VerifyHashedPassword(user, user.PasswordHash ?? "", model.ChangePassword.CurrentPassword);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("ChangePassword.CurrentPassword", "Mật khẩu hiện tại không đúng.");
                await ReloadProfile(model);
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            user.PasswordHash = hasher.HashPassword(user, model.ChangePassword.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Index", new { tab = "settings" });
        }

        // New: Upload avatar endpoint
        [HttpPost]
        [Route("Profile/UploadAvatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile avatar)
        {
            if (avatar == null || avatar.Length == 0)
                return BadRequest(new { success = false, message = "No file uploaded" });

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
                return Unauthorized(new { success = false, message = "Unauthorized" });

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext))
                return BadRequest(new { success = false, message = "Invalid file type" });

            const long maxBytes = 5 * 1024 * 1024; // 5 MB
            if (avatar.Length > maxBytes)
                return BadRequest(new { success = false, message = "File too large (max 5 MB)" });

            var uploadsRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");
            Directory.CreateDirectory(uploadsRoot);

            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsRoot, fileName);

            try
            {
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }

                var url = $"/uploads/avatars/{fileName}";

                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                if (user == null)
                {
                    // Clean up file if user not found
                    System.IO.File.Delete(filePath);
                    return NotFound(new { success = false, message = "User not found" });
                }

                // Optionally delete old avatar file (if it exists under /uploads/avatars)
                if (!string.IsNullOrEmpty(user.AvatarUrl) && user.AvatarUrl.StartsWith("/uploads/avatars/"))
                {
                    try
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.AvatarUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }
                    catch { /* ignore deletion errors */ }
                }

                user.AvatarUrl = url;
                user.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Json(new { success = true, url });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        private ProfilePageViewModel BuildProfilePageViewModel(User user)
        {
            return new ProfilePageViewModel
            {
                Profile = new ProfileViewModel
                {
                    UserId = user.UserId,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    DateOfBirth = user.DateOfBirth.HasValue
                        ? user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)
                        : null,
                    Gender = user.Gender,
                    AvatarUrl = user.AvatarUrl,
                    CreatedAt = user.CreatedAt == default ? DateTime.Now : user.CreatedAt,
                    EmailConfirmed = user.EmailConfirmed
                },
                ChangePassword = new ChangePasswordViewModel()
            };
        }

        private async Task ReloadProfile(ProfilePageViewModel model)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
                return;

            if (model.Profile == null || model.Profile.UserId == Guid.Empty)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
                if (user != null)
                {
                    model.Profile = new ProfileViewModel
                    {
                        UserId = user.UserId,
                        FullName = $"{user.FirstName} {user.LastName}",
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        DateOfBirth = user.DateOfBirth.HasValue
                            ? user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)
                            : null,
                        Gender = user.Gender,
                        AvatarUrl = user.AvatarUrl,
                        CreatedAt = user.CreatedAt == default ? DateTime.Now : user.CreatedAt,
                        EmailConfirmed = user.EmailConfirmed
                    };
                }
            }

            model.TestHistory = await _testService.GetUserTestHistoryAsync(userId);
        }

        [HttpPost]
        [Route("Profile/SendVerificationEmail")]
        public async Task<IActionResult> SendVerificationEmail()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
                return Json(new { success = false, message = "Unauthorized" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            if (user.EmailConfirmed)
                return Json(new { success = false, message = "Email đã được xác thực" });

            try
            {
                // Tạo token xác thực (sử dụng GUID đơn giản hoặc có thể dùng JWT)
                var token = Guid.NewGuid().ToString();
                
                // Lưu token vào ResetPasswordToken tạm thời (hoặc tạo bảng riêng cho EmailVerificationToken)
                user.ResetPasswordToken = token;
                user.ResetPasswordExpiry = DateTime.UtcNow.AddHours(24); // Token có hiệu lực 24 giờ
                await _context.SaveChangesAsync();

                // Tạo link xác thực
                var verificationLink = Url.Action("VerifyEmail", "Profile", 
                    new { userId = user.UserId, token = token }, 
                    Request.Scheme);

                // Gửi email
                var emailBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <h2 style='color: #4F46E5;'>Xác thực địa chỉ email của bạn</h2>
                        <p>Xin chào {user.FirstName} {user.LastName},</p>
                        <p>Cảm ơn bạn đã đăng ký tài khoản FinAI. Vui lòng nhấp vào nút bên dưới để xác thực địa chỉ email của bạn:</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{verificationLink}' 
                               style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                                      color: white;
                                      padding: 12px 30px;
                                      text-decoration: none;
                                      border-radius: 5px;
                                      display: inline-block;'>
                                Xác thực Email
                            </a>
                        </div>
                        <p>Hoặc copy link sau vào trình duyệt:</p>
                        <p style='background: #f3f4f6; padding: 10px; border-radius: 5px; word-break: break-all;'>
                            {verificationLink}
                        </p>
                        <p style='color: #6b7280; font-size: 14px;'>Link này sẽ hết hạn sau 24 giờ.</p>
                        <hr style='margin: 30px 0; border: none; border-top: 1px solid #e5e7eb;'>
                        <p style='color: #6b7280; font-size: 12px;'>
                            Nếu bạn không yêu cầu xác thực email này, vui lòng bỏ qua email này.
                        </p>
                    </div>
                ";

                await _emailService.SendEmailAsync(user.Email, "Xác thực địa chỉ email - FinAI", emailBody);

                return Json(new { success = true, message = "Email xác thực đã được gửi. Vui lòng kiểm tra hộp thư của bạn." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi gửi email: " + ex.Message });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Profile/VerifyEmail")]
        public async Task<IActionResult> VerifyEmail(Guid userId, string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Token xác thực không hợp lệ";
                return RedirectToAction("Index");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                TempData["Error"] = "Người dùng không tồn tại";
                return RedirectToAction("Login", "Authentication");
            }

            if (user.EmailConfirmed)
            {
                TempData["Warning"] = "Email đã được xác thực trước đó";
                return RedirectToAction("Index");
            }

            if (user.ResetPasswordToken != token)
            {
                TempData["Error"] = "Token xác thực không hợp lệ";
                return RedirectToAction("Index");
            }

            if (user.ResetPasswordExpiry.HasValue && user.ResetPasswordExpiry.Value < DateTime.UtcNow)
            {
                TempData["Error"] = "Token xác thực đã hết hạn. Vui lòng yêu cầu gửi lại email xác thực.";
                return RedirectToAction("Index");
            }

            // Xác thực email thành công
            user.EmailConfirmed = true;
            user.ResetPasswordToken = null;
            user.ResetPasswordExpiry = null;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xác thực email thành công! Tài khoản của bạn đã được kích hoạt.";
            return RedirectToAction("Index");
        }
    }
}