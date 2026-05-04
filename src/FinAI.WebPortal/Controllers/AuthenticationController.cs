using System.Security.Claims;
using System.Threading.Tasks;
using Azure.Core;
using FinAI.Infrastructure.Data;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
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
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken,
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
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Json(new
            {
                success = true,
                message = result.Message,
                accessToken = result.AccessToken,
                refreshToken = result.RefreshToken,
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
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = result.ExpiresAt
            });

            Response.Cookies.Append("RefreshToken", result.RefreshToken!, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            });

            return Json(new
            {
                success = true,
                message = result.Message,
                accessToken = result.AccessToken,
                user = result.User
            });
        }

        [HttpGet]
        public async Task<IActionResult> CheckAuth()
        {
            try
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                {
                    var userIdClaim = User.FindFirst("UserId")?.Value
                                      ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                    if (userIdClaim != null)
                    {
                        var user = await _authService.GetUserByIdAsync(Guid.Parse(userIdClaim));

                        if (user != null)
                        {
                            return Ok(new
                            {
                                authenticated = true,
                                userData = new
                                {
                                    name = user.LastName,
                                    email = user.Email,
                                    avatarUrl = user.AvatarUrl,
                                    role = user.Role?.RoleName
                                }
                            });
                        }
                    }
                }

                return Ok(new { authenticated = false });
            }
            catch
            {
                return Ok(new { authenticated = false });
            }
        }
        // Trang hiện ra để người dùng nhập Email
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        // Xử lý khi nhấn nút gửi Email
        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });

            var result = await _authService.GenerateResetTokenAsync(model.Email);

            if (result)
            {
                return Json(new
                {
                    success = true,
                    message = "Đã gửi mail đổi mật khẩu cho bạn! Vui lòng kiểm tra hộp thư nhé."
                });
            }
            else
            {
                return Json(new { success = false, message = "Email này không tồn tại trong hệ thống." });
            }
        }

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