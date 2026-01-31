using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinAI.Services;
using FinAI.ViewModels;
using System.Security.Claims;
using FinAI.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FinAI.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Polly;

namespace FinAI.WebPortal.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IAuthenticationService _authService;
        private readonly FinAIDbContext _db;

        public AuthenticationController(IAuthenticationService authService, FinAIDbContext db)
        {
            _authService = authService;
            _db = db;
        }


        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            var result = await _authService.LoginAsync(model);

            if (!result.Success)
            {
                return Json(new { success = false, message = result.Message });
            }

            Response.Cookies.Append("AccessToken", result.AccessToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            var isAdmin = false;
            if (result.User != null)
            {
                isAdmin = result.User.Role == "Admin";
            }

            return Json(new
            {
                success = true,
                message = result.Message,
                user = result.User,
                redirectUrl = isAdmin ? "/Admin/Dashboard" : "/"
            });
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });
            }

            var result = await _authService.RegisterAsync(model);

            if (!result.Success)
            {
                return Json(new { success = false, message = result.Message });
            }

            Response.Cookies.Append("AccessToken", result.AccessToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Json(new
            {
                success = true,
                message = result.Message,
                user = result.User,
                redirectUrl = "/"
            });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["RefreshToken"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken);
            }
            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["RefreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                return Json(new { success = false, message = "Không tìm thấy refresh token" });
            }

            var result = await _authService.RefreshTokenAsync(refreshToken);

            if (!result.Success)
            {
                Response.Cookies.Delete("AccessToken");
                Response.Cookies.Delete("RefreshToken");
                return Json(new { success = false, message = result.Message });
            }

            Response.Cookies.Append("AccessToken", result.AccessToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Json(new
            {
                success = true,
                message = result.Message,
                user = result.User
            });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> CheckAuth()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var name = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return Json(new { authenticated = false });
            }

            // Query DB to get AvatarUrl (and any other server-side profile fields)
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            var avatar = user?.AvatarUrl ?? string.Empty;
            var userIdReturned = user?.UserId.ToString() ?? userId; // fallback to claim

            var userData = new
            {
                userId = userIdReturned,
                name = name ?? (user != null ? $"{user.FirstName} {user.LastName}" : string.Empty),
                email = email,
                role = role,
                avatarUrl = avatar
            };

            return Json(new { authenticated = true, userData });
        }
        // Trang hiện ra để người dùng nhập Email
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        // Xử lý khi nhấn nút gửi Email
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Gọi Service gửi mail (nhớ inject IAuthenticationService vào constructor controller này)
            var result = await _authService.GenerateResetTokenAsync(model.Email);

            if (result)
                TempData["Success"] = "Hệ thống đã gửi link reset vào Email của bạn!";
            else
                ModelState.AddModelError("", "Email này không tồn tại.");

            return View(model);
        }
        // [HttpGet] ForgotPassword ... (đã có)
        // [HttpPost] ForgotPassword ... (đã có)

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            // Hiển thị form đặt lại mật khẩu
            var model = new ResetPasswordViewModel { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Bạn có thể viết logic trực tiếp ở đây hoặc gọi qua Service cho sạch
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null || user.ResetPasswordToken != model.Token || user.ResetPasswordExpiry < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Mã xác nhận không hợp lệ hoặc đã hết hạn.");
                return View(model);
            }

            // Hash mật khẩu mới
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, model.NewPassword);

            // Xóa dấu vết token
            user.ResetPasswordToken = null;
            user.ResetPasswordExpiry = null;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Đổi mật khẩu thành công! Hãy đăng nhập lại.";
            return RedirectToAction("Login");
        }
    }
}