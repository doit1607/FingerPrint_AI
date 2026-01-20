using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinAI.Services;
using FinAI.ViewModels;
using System.Security.Claims;

namespace FinAI.WebPortal.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IAuthenticationService _authService;

        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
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
                isAdmin = (result.User.Role == "Admin" || result.User.RoleId == 1);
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
                await _authService.LogoutAsync(refreshToken); // ← Revoke refresh token
            }

            // Clear cookies
            Response.Cookies.Delete("AccessToken");  // ← Xóa Access Token
            Response.Cookies.Delete("RefreshToken"); // ← Xóa Refresh Token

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
        public IActionResult CheckAuth()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { authenticated = false });
            }

            var userData = new
            {
                userId = userId,
                name = User.FindFirst(ClaimTypes.Name)?.Value,
                email = User.FindFirst(ClaimTypes.Email)?.Value,
                role = User.FindFirst(ClaimTypes.Role)?.Value
            };

            return Json(new { authenticated = true, userData });
        }
    }
}