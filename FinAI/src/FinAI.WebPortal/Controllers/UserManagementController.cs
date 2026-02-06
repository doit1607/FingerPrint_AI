using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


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
        [HttpGet]
        [Route("Users")]
        public async Task<IActionResult> Users(
        int page = 1,
        int pageSize = 15,
        string searchTerm = "",
        string roleFilter = "All",
        string statusFilter = "All")
        {
            var currentUserId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var model = await _userManagementService.GetUsersAsync(
                page,
                pageSize,
                searchTerm,
                roleFilter,
                statusFilter,
                currentUserId
            );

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
        [Route("DeactivateUser")]
        public async Task<IActionResult> DeactivateUser([FromBody] Guid id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserGuid = Guid.Parse(currentUserId!);

            // ❌ Không cho tự xoá chính mình
            if (id == currentUserGuid)
            {
                return Json(new
                {
                    success = false,
                    message = "You cannot deactivate your own account."
                });
            }

            var result = await _userManagementService.DeleteUserAsync(id);

            return Json(new
            {
                success = result,
                message = result ? "User deactivated successfully" : "User not found"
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

        [HttpGet]
        [Route("GetUser/{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        { 
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
                return Json(new 
                { 
                    success = false, message = "User not found" 
                });
            return Json(new 
            { success = true, data = user 
            }); 
        }

        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(
    int page = 1,
    string searchTerm = "",
    string roleFilter = "All",
    string statusFilter = "All")
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserGuid = Guid.Parse(currentUserId!);

            var model = await _userManagementService.GetUsersAsync(
                page, 10, searchTerm, roleFilter, statusFilter, currentUserGuid);

            return Json(new { success = true, data = model });
        }
    }
}
