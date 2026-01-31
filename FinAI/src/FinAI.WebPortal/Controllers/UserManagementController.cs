using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class UserManagementController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        public UserManagementController(IUserManagementService userManagementService)
        {
            _userManagementService = userManagementService;
        }
        [Route("Users")]
        public async Task<IActionResult> Users(int page = 1, string searchTerm = "",
                    string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(
                page, 10, searchTerm, roleFilter, statusFilter);

            return View(model);
        }

        [HttpPost]
        [Route("CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userDto = await _userManagementService.CreateUserAsync(model);

            if (!userDto)
                return Json(new { success = false, message = "Email already exists or invalid role" });

            return Json(new
            {
                success = true,
                message = "User created successfully",
                data = userDto
            });
        }

        [HttpPost]
        [Route("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] EditUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var success = await _userManagementService.UpdateUserAsync(model);

            return Json(new
            {
                success,
                message = success ? "User updated successfully" : "User not found"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromBody] Guid id)
        {
            if (id == Guid.Empty)
                return Json(new { success = false, message = "Invalid user id" });

            var result = await _userManagementService.DeleteUserAsync(id);

            return Json(new
            {
                success = result,
                message = result ? "User deleted successfully" : "User not found"
            });
        }

        //[HttpPost]
        //[Route("ToggleUserStatus")]
        //public async Task<IActionResult> ToggleUserStatus([FromBody] Guid id)
        //{
        //    if (id == Guid.Empty)
        //        return Json(new { success = false, message = "Invalid user id" });

        //    var result = await _userManagementService.ToggleUserStatusAsync(id);

        //    return Json(new
        //    {
        //        success = result,
        //        message = result ? "User status updated successfully" : "User not found"
        //    });
        //}

        [HttpGet("GetUser/{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new
            {
                success = true,
                data = new
                {
                    id = user.Id,
                    name = user.FullName, // JS đang dùng user.name
                    email = user.Email,
                    role = user.Role,
                    status = user.Status
                }
            });
        }

        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(int page = 1, string searchTerm = "",
            string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(page, 10, searchTerm, roleFilter, statusFilter);
            return Json(new { success = true, data = model });
        }
    }
}
