using System.Security.Claims;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> Index() // Bỏ tham số model thừa ở đây đi
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                return RedirectToAction("Login", "Authentication");
            }

            // 2. Query DB theo ID lấy được
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId); // Thêm await/Async cho chuẩn
            if (user == null) return NotFound();

            var testHistory = await _testService.GetUserTestHistoryAsync(userId);

            // Tạo ViewModel
            var viewModel = BuildProfilePageViewModel(user);

            // Gán dữ liệu lịch sử vào
            viewModel.TestHistory = testHistory;

            // ❌ SAI: return View(BuildProfilePageViewModel(user)); -> Dòng này tạo mới lại từ đầu, mất TestHistory

            // ✅ ĐÚNG: Trả về biến viewModel đã có dữ liệu
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfilePageViewModel model) // ✅ Chuyển thành async Task
        {
            ModelState.Remove("ChangePassword.CurrentPassword");
            ModelState.Remove("ChangePassword.NewPassword");
            ModelState.Remove("ChangePassword.ConfirmPassword");

            // Xóa các lỗi validation của phần Password vì đang ở tab Info
            if (!ModelState.IsValid)
            {
                await ReloadProfile(model); // ✅ Thêm await
                return View(model);
            }

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid currentUserId))
                return Unauthorized();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == currentUserId);
            if (user == null) return NotFound();

            // Cập nhật thông tin User
            var names = (model.Profile.FullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = names.Length > 0 ? names.First() : user.FirstName;
            user.LastName = names.Length > 1 ? string.Join(" ", names.Skip(1)) : user.LastName;

            user.PhoneNumber = model.Profile.PhoneNumber;

            user.DateOfBirth = model.Profile.DateOfBirth.HasValue
                ? DateOnly.FromDateTime(model.Profile.DateOfBirth.Value)
                : null;

            user.Gender = model.Profile.Gender;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(); // ✅ Thêm await

            TempData["Success"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfilePageViewModel model) // ✅ Chuyển thành async Task
        {
            ModelState.Remove("Profile.UserId");
            ModelState.Remove("Profile.FullName");
            ModelState.Remove("Profile.Email");
            ModelState.Remove("Profile.PhoneNumber");
            ModelState.Remove("Profile.DateOfBirth");
            ModelState.Remove("Profile.Gender");

            if (!ModelState.IsValid)
            {
                await ReloadProfile(model); // ✅ Thêm await
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null) return NotFound();

            var hasher = new PasswordHasher<User>();
            var verifyResult = hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.ChangePassword.CurrentPassword
            );

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("ChangePassword.CurrentPassword", "Mật khẩu hiện tại không đúng");

                await ReloadProfile(model); // ✅ Thêm await
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            user.PasswordHash = hasher.HashPassword(user, model.ChangePassword.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(); // ✅ Thêm await

            TempData["Success"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Index", new { tab = "settings" });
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

        private async Task ReloadProfile(ProfilePageViewModel model) // ✅ Đã sửa chuẩn Async
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
                return;

            // Load lại User info nếu model bị null (trường hợp hiếm)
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