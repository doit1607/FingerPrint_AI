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

        public ProfileController(FinAIDbContext context, ITestService testService)
        {
            _context = context;
            _testService = testService;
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
                    CreatedAt = user.CreatedAt == default ? DateTime.Now : user.CreatedAt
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
                        CreatedAt = user.CreatedAt == default ? DateTime.Now : user.CreatedAt
                    };
                }
            }

            model.TestHistory = await _testService.GetUserTestHistoryAsync(userId);
        }
    }
}