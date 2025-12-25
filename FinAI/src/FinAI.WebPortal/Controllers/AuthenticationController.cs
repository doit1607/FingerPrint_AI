using Microsoft.AspNetCore.Mvc;
using Services;
using FinAI.ViewModels;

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

            var (success, message, user) = await _authService.LoginAsync(model);

            if (!success || user == null)
            {
                return Json(new { success = false, message });
            }

            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? "Customer");

            return Json(new { 
                success = true, 
                message,
                userName = $"{user.FirstName} {user.LastName}",
                userRole = user.Role?.RoleName ?? "Customer",
                redirectUrl = "/" 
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

            var (success, message, user) = await _authService.RegisterAsync(model);

            if (!success || user == null)
            {
                return Json(new { success = false, message });
            }

            // Auto login
            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
            HttpContext.Session.SetString("UserRole", user.Role?.RoleName ?? "Customer");

            return Json(new { 
                success = true, 
                message,
                userName = $"{user.FirstName} {user.LastName}",
                userRole = user.Role?.RoleName ?? "Customer",
                redirectUrl = "/" 
            });
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult CheckAuth()
        {
            var userId = HttpContext.Session.GetString("UserId");
            
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { authenticated = false });
            }

            var userData = new
            {
                name = HttpContext.Session.GetString("UserName"),
                email = HttpContext.Session.GetString("UserEmail"),
                role = HttpContext.Session.GetString("UserRole")
            };

            return Json(new { authenticated = true, userData });
        }
    }
}
