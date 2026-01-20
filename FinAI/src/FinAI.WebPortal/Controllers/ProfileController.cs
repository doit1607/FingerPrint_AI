using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class ProfileController : Controller
    {
        private readonly FinAIDbContext _context;

        public ProfileController(FinAIDbContext context)
        {
            _context = context;
        }

        // ===================== GET =====================
        [HttpGet]
        public IActionResult Index()
        {
            int userId = 1;

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return NotFound();

            return View(BuildProfilePageViewModel(user));
        }

        // ===================== UPDATE PROFILE =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ProfilePageViewModel model)
        {
            // Ignore ChangePassword validation when updating profile form
            ModelState.Remove("ChangePassword.CurrentPassword");
            ModelState.Remove("ChangePassword.NewPassword");
            ModelState.Remove("ChangePassword.ConfirmPassword");

            if (!ModelState.IsValid)
            {
                ReloadProfile(model);
                return View(model);
            }

            var user = _context.Users.FirstOrDefault(u => u.UserId == model.Profile.UserId);
            if (user == null) return NotFound();

            var names = (model.Profile.FullName ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = names.Length > 0 ? names.First() : user.FirstName;
            user.LastName = names.Length > 1 ? string.Join(" ", names.Skip(1)) : user.LastName;

            user.PhoneNumber = model.Profile.PhoneNumber;
            
            // ✅ FIX: Convert DateTime? → DateOnly?
            user.DateOfBirth = model.Profile.DateOfBirth.HasValue 
                ? DateOnly.FromDateTime(model.Profile.DateOfBirth.Value) 
                : null;
            
            user.Gender = model.Profile.Gender;
            user.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            TempData["Success"] = "Cập nhật thông tin thành công";
            return RedirectToAction("Index");
        }

        // ===================== CHANGE PASSWORD =====================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ProfilePageViewModel model)
        {
            // Chỉ validate ChangePassword, bỏ Profile
            ModelState.Remove("Profile.UserId");
            ModelState.Remove("Profile.FullName");
            ModelState.Remove("Profile.Email");
            ModelState.Remove("Profile.PhoneNumber");
            ModelState.Remove("Profile.DateOfBirth");
            ModelState.Remove("Profile.Gender");

            if (!ModelState.IsValid)
            {
                ReloadProfile(model);
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            int userId = 1;
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return NotFound();

            var hasher = new PasswordHasher<User>();

            var verifyResult = hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                model.ChangePassword.CurrentPassword
            );

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "ChangePassword.CurrentPassword",
                    "Mật khẩu hiện tại không đúng"
                );

                ReloadProfile(model);
                ViewData["ActiveTab"] = "settings";
                return View("Index", model);
            }

            // Hash mật khẩu mới
            user.PasswordHash = hasher.HashPassword(user, model.ChangePassword.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();

            TempData["Success"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Index", new { tab = "settings" });
        }

        // ===================== HELPERS =====================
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
                    // ✅ FIX: Convert DateOnly? → DateTime?
                    DateOfBirth = user.DateOfBirth.HasValue 
                        ? user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue) 
                        : null,
                    Gender = user.Gender
                },
                ChangePassword = new ChangePasswordViewModel()
            };
        }

        private void ReloadProfile(ProfilePageViewModel model)
        {
            int userId = 1;
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return;

            model.Profile = new ProfileViewModel
            {
                UserId = user.UserId,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                // ✅ FIX: Convert DateOnly? → DateTime?
                DateOfBirth = user.DateOfBirth.HasValue 
                    ? user.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue) 
                    : null,
                Gender = user.Gender
            };
        }
    }
}
