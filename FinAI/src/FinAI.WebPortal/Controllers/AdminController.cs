using System.Globalization;
using System.Text;
using System.Text.Json;
using CsvHelper;
using CsvHelper.Configuration;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IServiceManagementService _serviceManagementService;
        private readonly IBlogManagementService _blogManagementService;
        private readonly ITestManagementService _testManagementService;
        private readonly IQuestionManagementService _questionManagementService;
        private readonly IVarkStyleService _varkStyleService;
        private readonly IPersonalityTypeService _personalityTypeService;

        private readonly ILogger<AdminController> _logger;
        private readonly FinAIDbContext _context;

        public AdminController(
            IUserManagementService userManagementService,
            IServiceManagementService serviceManagementService,
            IBlogManagementService blogManagementService,
            ITestManagementService testManagementService,
            IQuestionManagementService questionManagementService,
            IVarkStyleService varkStyleService,
            IPersonalityTypeService personalityTypeService,
            ILogger<AdminController> logger,
            FinAIDbContext context)
        {
            _userManagementService = userManagementService;
            _serviceManagementService = serviceManagementService;
            _blogManagementService = blogManagementService;
            _testManagementService = testManagementService;
            _questionManagementService = questionManagementService;
            _varkStyleService = varkStyleService;
            _personalityTypeService = personalityTypeService;
            _context = context;
            _logger = logger;
        }

        #region View Actions
        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> Users(int page = 1, string searchTerm = "",
                    string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(
                page, 10, searchTerm, roleFilter, statusFilter);

            return View(model);
        }

        public async Task<IActionResult> Services(int page = 1, string searchTerm = "",
            string categoryFilter = "All", string statusFilter = "All")
        {
            var model = await _serviceManagementService.GetServicesAsync(
                page, 10, searchTerm, categoryFilter, statusFilter);

            return View(model);
        }

        public async Task<IActionResult> Blogs(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All", string sortBy = "Newest")
        {
            var model = await _blogManagementService.GetBlogPostsAsync(
                page: page,
                pageSize: 10,
                searchTerm: searchTerm,
                categoryFilter: categoryFilter,
                statusFilter: statusFilter,
                sortBy: sortBy
            );
            var categories = await _context.BlogCategories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder)
        .Select(c => new { c.CategoryId, c.CategoryName })
        .ToListAsync();
            ViewBag.Categories = categories;
            return View(model);
        }

        #endregion

        #region User Management API
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Admin/CreateUser")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userDto = await _userManagementService.CreateUserAsync(model);

            if (userDto == null)
                return Json(new { success = false, message = "Email already exists or invalid role" });

            return Json(new
            {
                success = true,
                message = "User created successfully",
                data = userDto
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Admin/UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] EditUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userDto = await _userManagementService.UpdateUserAsync(model);

            if (userDto == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new
            {
                success = true,
                message = "User updated successfully",
                data = userDto
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Admin/DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromBody] Guid id)
        {
                if (id ==Guid.Empty)
                return Json(new { success = false, message = "Invalid user id" });

            var result = await _userManagementService.DeleteUserAsync(id);

            return Json(new
            {
                success = result,
                message = result ? "User deleted successfully" : "User not found"
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("Admin/ToggleUserStatus")]
        public async Task<IActionResult> ToggleUserStatus([FromBody] Guid id)
        {
            if (id == Guid.Empty)
                return Json(new { success = false, message = "Invalid user id" });

            var result = await _userManagementService.ToggleUserStatusAsync(id);

            return Json(new
            {
                success = result,
                message = result ? "User status updated successfully" : "User not found"
            });
        }

        [HttpGet]
        [Route("Admin/GetUser/{id}")]
        public async Task<IActionResult> GetUser(Guid id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new { success = true, data = user });
        }

        [HttpGet]
        [Route("Admin/GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(int page = 1, string searchTerm = "",
            string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(page, 10, searchTerm, roleFilter, statusFilter);
            return Json(new { success = true, data = model });
        }

        #endregion

        #region Service Management

        [HttpGet]
        public async Task<IActionResult> GetAllServices()
        {
            try
            {
                var services = await _context.Services
                    .Include(s => s.UserSubscriptions)
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync();

                var result = services.Select(s => new
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    ServiceSlug = s.ServiceSlug,
                    Description = s.Description,
                    Price = s.Price,
                    Currency = s.Currency,
                    ServiceType = s.ServiceType,
                    DurationDay = s.DurationDay,
                    Features = Helper.ParseFeaturesFromJson(s.Features),
                    IsPopular = s.IsPopular,
                    IsActive = s.IsActive,
                    DisplayOrder = s.DisplayOrder,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    FormattedPrice = Helper.FormatPrice(s.Price, s.Currency),
                    TotalSubscribers = s.UserSubscriptions.Count(us => us.Status == "Active")
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading services");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải dữ liệu dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetServiceDetail(Guid id)
        {
            try
            {
                var service = await _context.Services
                    .Include(s => s.UserSubscriptions)
                    .FirstOrDefaultAsync(s => s.ServiceId == id);

                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                var result = new
                {
                    ServiceId = service.ServiceId,
                    ServiceName = service.ServiceName,
                    ServiceSlug = service.ServiceSlug,
                    Description = service.Description,
                    Price = service.Price,
                    Currency = service.Currency,
                    ServiceType = service.ServiceType,
                    DurationDay = service.DurationDay,
                    Features = Helper.ParseFeaturesFromJson(service.Features),
                    FeaturesRaw = service.Features ?? "[]",
                    IsPopular = service.IsPopular,
                    IsActive = service.IsActive,
                    DisplayOrder = service.DisplayOrder,
                    CreatedAt = service.CreatedAt,
                    UpdatedAt = service.UpdatedAt,
                    TotalSubscribers = service.UserSubscriptions.Count(us => us.Status == "Active")
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading service detail");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải chi tiết dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("Admin/CreateNewService")]
        public async Task<IActionResult> CreateNewService([FromBody] CreateServiceDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                var slug = Helper.GenerateSlug(model.ServiceName);

                var service = new Service
                {
                    ServiceName = model.ServiceName,
                    ServiceSlug = slug,
                    Description = model.Description,
                    Price = model.Price,
                    Currency = model.Currency ?? "VND",
                    ServiceType = model.ServiceType,
                    DurationDay = model.DurationDay,
                    Features = Helper.ConvertFeaturesToJson(model.Features),
                    IsPopular = model.IsPopular,
                    IsActive = true,
                    DisplayOrder = model.DisplayOrder,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Tạo dịch vụ thành công!",
                    serviceId = service.ServiceId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating service");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tạo dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPut]
        [Route("Admin/UpdateExistingService/{id}")]
        public async Task<IActionResult> UpdateExistingService(Guid id, [FromBody] UpdateServiceDto model)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.ServiceName = model.ServiceName;
                service.ServiceSlug = Helper.GenerateSlug(model.ServiceName);
                service.Description = model.Description;
                service.Price = model.Price;
                service.Currency = model.Currency ?? service.Currency;
                service.ServiceType = model.ServiceType;
                service.DurationDay = model.DurationDay;
                service.IsActive = model.IsActive;
                service.Features = Helper.ConvertFeaturesToJson(model.Features);
                service.IsPopular = model.IsPopular;
                service.DisplayOrder = model.DisplayOrder;
                service.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật dịch vụ thành công!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating service");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi cập nhật dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpDelete]
        [Route("Admin/DeleteExistingService/{id}")]
        public async Task<IActionResult> DeleteExistingService(Guid id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa dịch vụ thành công!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting service");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi xóa dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("Admin/ToggleServiceActiveStatus/{id}")]
        public async Task<IActionResult> ToggleServiceActiveStatus(Guid id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.IsActive = !service.IsActive;
                service.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"Dịch vụ đã được {(service.IsActive ? "kích hoạt" : "vô hiệu hóa")}!",
                    isActive = service.IsActive
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling service status");
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi thay đổi trạng thái",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("Admin/GetDashboardStats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var totalServices = await _context.Services.CountAsync();
                var activeServices = await _context.Services.CountAsync(s => s.IsActive);
                var totalUsers = await _context.Users.CountAsync();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalServices,
                        activeServices,
                        totalUsers,
                        timestamp = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return Json(new { success = false, message = ex.Message });
            }
        }

        #endregion

        #region Blog Management

        [HttpGet]
        [Route("Admin/GetBlogPostCategories")]
        public async Task<IActionResult> GetBlogPostCategories()
        {
            try
            {
                var categories = await _blogManagementService.GetBlogPostCategoriesAsync();
                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/CreateBlogPost")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Json(new { success = false, message = "Không xác định được người dùng đăng nhập" });

            if (Guid.TryParse(userIdClaim.Value, out Guid authorId))
            {
                model.AuthorId = authorId;
            }
            else
            {
                return Json(new { success = false, message = "UserId không hợp lệ" });
            }

            var result = await _blogManagementService.CreateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Blog post created successfully" : "Failed to create blog post"
            });
        }

        [HttpPost]
        [Route("Admin/UpdateBlogPost")]
        public async Task<IActionResult> UpdateBlogPost([FromBody] EditBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.UpdateBlogPostAsync(model);
            return Json(new
            {
                success = result,
                message = result ? "Post updated successfully" : "Failed to update blog post"
            });

        }

        [HttpPost]
        [Route("Admin/DeleteBlogPost")]
        public async Task<IActionResult> DeleteBlogPost(Guid id)
        {
            var result = await _blogManagementService.DeleteBlogPostAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Blog post deleted successfully" : "Failed to delete blog post"
            });
        }

        [HttpPost]
        [Route("Admin/ToggleFeatured")]
        public async Task<IActionResult> ToggleFeatured(Guid id)
        {
            var result = await _blogManagementService.ToggleFeaturedAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Featured status updated" : "Failed to update featured status"
            });
        }

        [HttpPost]
        [Route("Admin/PublishBlogPost")]
        public async Task<IActionResult> PublishBlogPost(Guid id)
        {
            var result = await _blogManagementService.PublishBlogPostAsync(id);
            return Json(new
            {
                success = result,
                message = result ? "Blog post published successfully" : "Failed to publish blog post"
            });
        }

        [HttpGet]
        [Route("Admin/GetBlogPost/{id}")]
        public async Task<IActionResult> GetBlogPost(Guid id)
        {
            var post = await _blogManagementService.GetBlogPostByIdAsync(id);
            if (post == null)
                return Json(new { success = false, message = "Blog post not found" });

            return Json(new { success = true, data = post });
        }

        #endregion

        #region Test Management

        [HttpGet]
        public async Task<IActionResult> Tests(int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            var model = await _testManagementService.GetTestsAsync(page, 12, searchTerm, categoryFilter);
            return View(model);
        }

        [HttpGet]
        [Route("Admin/GetAllTests")]
        public async Task<IActionResult> GetAllTests(int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            var model = await _testManagementService.GetTestsAsync(page, 12, searchTerm, categoryFilter);
            return Json(new { success = true, data = model });
        }

        [HttpPost]
        [Route("Admin/CreateTest")]
        public async Task<IActionResult> CreateTest([FromBody] CreateTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
                }

                var result = await _testManagementService.CreateTestAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Tạo bài test thành công!" : "Không thể tạo bài test."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating test");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Admin/Tests/Update/{id}")]
        public async Task<IActionResult> UpdateTest(Guid id, [FromBody] UpdateTestViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
                }

                model.Id = id;
                var result = await _testManagementService.UpdateTestAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Cập nhật bài test thành công!" : "Không thể cập nhật bài test."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating test");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Admin/Tests/Delete/{id}")]
        public async Task<IActionResult> DeleteTest(Guid id)
        {
            try
            {
                var result = await _testManagementService.DeleteTestAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã xóa bài test thành công!" : "Không thể xóa bài test."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting test");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/Tests/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleTestStatus(Guid id)
        {
            try
            {
                var result = await _testManagementService.ToggleTestStatusAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã thay đổi trạng thái thành công!" : "Không thể thay đổi trạng thái."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling test status");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/GetTest/{id}")]
        public async Task<IActionResult> GetTest(Guid id)
        {
            try
            {
                var test = await _testManagementService.GetTestByIdAsync(id);
                if (test == null)
                    return Json(new { success = false, message = "Không tìm thấy bài test" });

                return Json(new { success = true, data = test });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting test");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/GetTestCategories")]
        public async Task<IActionResult> GetTestCategories()
        {
            try
            {
                var categories = await _testManagementService.GetTestCategoriesAsync();
                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/Details/{id}")]
        public async Task<IActionResult> TestDetail(Guid id, int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            try
            {
                var model = await _testManagementService.GetTestDetailAsync(id, page, 20, searchTerm, categoryFilter);
                if (model == null)
                    return NotFound();

                return View("TestDetail", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading test detail");
                return RedirectToAction("Tests");
            }
        }

        #endregion

        #region Question Management

        [HttpGet]
        [Route("Admin/Questions/Get/{id}")]
        public async Task<IActionResult> GetQuestion(Guid id)
        {
            try
            {
                var question = await _questionManagementService.GetQuestionByIdAsync(id);
                if (question == null)
                    return Json(new { success = false, message = "Không tìm thấy câu hỏi" });

                return Json(new { success = true, data = question });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting question");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/Questions/Create")]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                var questionId = await _questionManagementService.CreateQuestionAsync(model);
                return Json(new
                {
                    success = questionId != Guid.Empty,
                    questionId,
                    message = questionId != Guid.Empty ? "Tạo câu hỏi thành công!" : "Không thể tạo câu hỏi."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating question");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Admin/Questions/Update/{id}")]
        public async Task<IActionResult> UpdateQuestion(Guid id, [FromBody] UpdateQuestionViewModel model)
        {
            try
            {
                model.QuestionId = id;
                var result = await _questionManagementService.UpdateQuestionAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Cập nhật câu hỏi thành công!" : "Không thể cập nhật câu hỏi."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating question");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Admin/Questions/Delete/{id}")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            try
            {
                var result = await _questionManagementService.DeleteQuestionAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã xóa câu hỏi!" : "Không thể xóa câu hỏi."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting question");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/Questions/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleQuestionStatus(Guid id)
        {
            try
            {
                var result = await _questionManagementService.ToggleQuestionStatusAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã thay đổi trạng thái!" : "Không thể thay đổi trạng thái."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling question status");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // Replace the previous GetQuestions method with this one.
        [HttpGet]
        [Route("Admin/Tests/GetQuestions/{id}")]
        public async Task<IActionResult> GetQuestions(Guid id)
        {
            try
            {
                var questions = await _questionManagementService.GetQuestionsByTestIdAsync(id);
                return Json(new { success = true, data = questions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting questions for test: {Id}", id);
                return Json(new { success = false, message = "Lỗi khi tải câu hỏi" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/DownloadCsvTemplate")]
        public IActionResult DownloadCsvTemplate()
        {
            var csv =
                "QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionB,OptionC,OptionD,OptionValueA,OptionValueB,OptionValueC,OptionValueD,PointValueA,PointValueB,PointValueC,PointValueD,ScoreDimensionA,ScoreDimensionB,ScoreDimensionC,ScoreDimensionD\r\n" +
                "Bạn là người Thanh Hóa?,SingleChoice,true,VARK,A,B,C,D,V,A,R,K,1,1,1,1,V,A,R,K\r\n" +
                "Nói rằng mình là người Thanh Hóa?,SingleChoice,true,VARK,A,B,C,D,V,A,R,K,1,1,1,1,V,A,R,K";

            var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv))
                .ToArray();

            return File(bytes, "text/csv", "template_import_questions.csv");
        }

        [HttpPost]
        [Route("Admin/Tests/Questions/ImportQuestions")]
        public async Task<IActionResult> ImportQuestions(Guid testId)
        {
            try
            {
                var file = Request.Form.Files.FirstOrDefault();
                if (file == null || file.Length == 0)
                    return Json(new { success = false, message = "Vui lòng chọn file hợp lệ." });

                // Xóa toàn bộ câu hỏi cũ
                var oldQuestions = await _context.Questions
                    .Where(q => q.TestId == testId)
                    .Include(q => q.AnswerOptions)
                    .ToListAsync();

                if (oldQuestions.Any())
                {
                    var oldOptions = oldQuestions.SelectMany(q => q.AnswerOptions).ToList();
                    _context.AnswerOptions.RemoveRange(oldOptions);
                    _context.Questions.RemoveRange(oldQuestions);
                    await _context.SaveChangesAsync();
                }

                // Đọc file CSV bằng CsvHelper
                var questions = new List<CreateQuestionViewModel>();
                int displayOrder = 1;
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    stream.Position = 0;
                    using (var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        csv.Read();
                        csv.ReadHeader();
                        while (csv.Read())
                        {
                            var answerOptions = new List<CreateAnswerOptionViewModel>();
                            for (int i = 0; i < 4; i++)
                            {
                                var optionText = csv.GetField($"Option{(char)('A' + i)}");
                                if (!string.IsNullOrWhiteSpace(optionText))
                                {
                                    answerOptions.Add(new CreateAnswerOptionViewModel
                                    {
                                        OptionText = optionText.Trim(),
                                        OptionValue = csv.GetField($"OptionValue{(char)('A' + i)}")?.Trim(),
                                        PointValue = int.TryParse(csv.GetField($"PointValue{(char)('A' + i)}"), out var pv) ? pv : 0,
                                        ScoreDimension = csv.GetField($"ScoreDimension{(char)('A' + i)}")?.Trim(),
                                        DisplayOrder = i + 1
                                    });
                                }
                            }
                            if (!answerOptions.Any())
                                continue;

                            questions.Add(new CreateQuestionViewModel
                            {
                                TestId = testId,
                                QuestionText = csv.GetField("QuestionText")?.Trim(),
                                QuestionType = csv.GetField("QuestionType")?.Trim(),
                                IsRequired = csv.GetField("IsRequired")?.Trim().ToLower() == "true",
                                QuestionCategory = csv.GetField("QuestionCategory")?.Trim(),
                                AnswerOptions = answerOptions,
                                DisplayOrder = displayOrder
                            });
                            displayOrder++;
                        }
                    }
                }

                foreach (var q in questions)
                {
                    await _questionManagementService.CreateQuestionAsync(q);
                }

                return Json(new
                {
                    success = true,
                    message = $"Đã import {questions.Count} câu hỏi thành công!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import questions failed");
                return Json(new
                {
                    success = false,
                    message = "Lỗi import: " + ex.Message
                });
            }
        }

        #endregion

        #region Messages

        [HttpGet]
        public async Task<IActionResult> Messages(string? activeId = null) 
        {
            var adminIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (adminIdClaim == null || !Guid.TryParse(adminIdClaim.Value, out Guid adminId))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var allMessages = await _context.Messages
                .Where(m => m.ReceiverId == adminId || m.SenderId == adminId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            var conversations = new List<ConversationDto>();
            var userGroups = allMessages
                .Where(m => m.SenderId != null && m.ReceiverId != null)
                .GroupBy(m => m.SenderId == adminId ? m.ReceiverId : m.SenderId)
                .ToList();

            foreach (var group in userGroups)
            {
                var userId = group.Key ?? Guid.Empty;
                var user = await _context.Users.FindAsync(userId);
                if (user == null) continue;

                var lastMsg = group.First(); // Do đã sort ở trên
                conversations.Add(new ConversationDto
                {
                    Id = userId,
                    GuestSessionId = null,
                    UserId = userId,
                    UserName = $"{user.FirstName} {user.LastName}",
                    UserAvatar = user.AvatarUrl ?? "/assets/img/default-user.jpg",
                    LastMessage = lastMsg.Content,
                    LastMessageTime = lastMsg.CreatedAt,
                    UnreadCount = group.Count(m => !m.IsRead && m.ReceiverId == adminId),
                    Messages = group.OrderBy(m => m.CreatedAt).Select(MapToDto).ToList()
                });
            }

            // Nhóm B: Hội thoại với Khách (SenderId = null)
            var guestGroups = allMessages
                .Where(m => m.GuestSessionId != null) // Tin nhắn Khách <-> Admin
                .GroupBy(m => m.GuestSessionId)
                .ToList();

            foreach (var group in guestGroups)
            {
                var sessionId = group.Key;
                var lastMsg = group.First();

                // Tên hiển thị: Lấy SenderName của tin nhắn đầu tiên khách gửi (hoặc tin nhắn mới nhất)
                // Nếu Admin gửi tin thì SenderName là "Admin", nên phải tìm tin nào SenderId=null để lấy tên khách
                var guestName = group.FirstOrDefault(m => m.SenderId == null)?.SenderName ?? "Khách vãng lai";

                conversations.Add(new ConversationDto
                {
                    Id = Guid.Empty, // Khách không có User ID
                    GuestSessionId = sessionId, // Dùng cái này để định danh
                    UserId = Guid.Empty,
                    UserName = guestName,
                    UserAvatar = "/assets/img/default-user.jpg",
                    LastMessage = lastMsg.Content,
                    LastMessageTime = lastMsg.CreatedAt,
                    UnreadCount = group.Count(m => !m.IsRead && m.ReceiverId == adminId),
                    Messages = group.OrderBy(m => m.CreatedAt).Select(MapToDto).ToList()
                });
            }

            // 3. Sắp xếp lại list hội thoại theo tin nhắn mới nhất
            conversations = conversations.OrderByDescending(c => c.LastMessageTime).ToList();

            // 4. Chọn hội thoại active
            ConversationDto? activeConversation = null;
            if (!string.IsNullOrEmpty(activeId))
            {
                if (activeId.StartsWith("u_")) // User
                {
                    var guidString = activeId.Substring(2);
                    if (Guid.TryParse(guidString, out Guid uid))
                    {
                        activeConversation = conversations.FirstOrDefault(c => c.UserId == uid);
                    }
                }
                else if (activeId.StartsWith("g_")) // Guest
                {
                    string sid = activeId.Substring(2);
                    activeConversation = conversations.FirstOrDefault(c => c.GuestSessionId == sid);
                }
            }

            // Nếu không tìm thấy hoặc không chọn, lấy cái đầu tiên
            activeConversation ??= conversations.FirstOrDefault();

            var model = new MessageViewModel
            {
                Conversations = conversations,
                ActiveConversation = activeConversation,
                UnreadCount = conversations.Sum(c => c.UnreadCount)
            };

            return View(model);
        }

        [HttpPost]
        [Route("Admin/ReplyMessage")]
        // [Authorize(Roles = "Admin")] // Bật cái này lên nếu đã cấu hình Role
        public async Task<IActionResult> ReplyMessage([FromBody] ReplyViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                Guid senderId = Guid.Empty;

                // Nếu có đăng nhập thì lấy ID thật, nếu không (đang test) thì để rỗng hoặc hardcode Guid của admin
                if (userIdClaim != null)
                {
                    Guid.TryParse(userIdClaim.Value, out senderId);
                }
                else
                {
                    var adminUser = await _context.Users.Include(u => u.Role) .Where(u => u.Role.RoleName == "Admin").FirstOrDefaultAsync();

                    if (adminUser != null)
                    {
                        senderId = adminUser.UserId;
                    }
                    else
                    {
                        return BadRequest(new { message = "Lỗi: Không tìm thấy bất kỳ tài khoản Admin nào trong hệ thống!" });
                    }
                }

                var msg = new Message
                {
                    SenderId = senderId,
                    SenderName = "Admin Support",
                    Content = model.Content,
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false,

                    ReceiverId = model.ReceiverUserId,
                    GuestSessionId = model.GuestSessionId
                };

                _context.Messages.Add(msg);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        private MessageDto MapToDto(Message m)
        {
            return new MessageDto
            {
                Id = m.MessageId,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                AttachmentUrl = m.AttachmentUrl,
                IsRead = m.IsRead,
                CreatedAt = m.CreatedAt,
                SenderName = m.SenderName,
                GuestSessionId = m.GuestSessionId
            };
        }

        #endregion

        #region PersonalityTypes Management

        [HttpGet]
        [Route("Admin/PersonalityTypes")]
        public async Task<IActionResult> PersonalityTypes(
            int page = 1,
            int pageSize = 10,
            string? searchTerm = null,
            Guid? categoryFilter = null)
        {
            try
            {
                var viewModel = await _personalityTypeService.GetPersonalityTypesAsync(
                    page,
                    pageSize,
                    searchTerm,
                    categoryFilter);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading personality types");
                TempData["Error"] = "Có lỗi xảy ra khi tải danh sách loại tính cách";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CreatePersonalityType()
        {
            try
            {
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(new CreatePersonalityTypeViewModel());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create personality type form");
                TempData["Error"] = "Có lỗi xảy ra";
                return RedirectToAction("PersonalityTypes");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePersonalityType(CreatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }

                var success = await _personalityTypeService.CreatePersonalityTypeAsync(model);

                if (success)
                {
                    TempData["Success"] = $"Đã tạo loại tính cách {model.TypeCode} thành công!";
                    return RedirectToAction("PersonalityTypes");
                }
                else
                {
                    ModelState.AddModelError("", "Mã loại tính cách đã tồn tại hoặc có lỗi xảy ra");
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating personality type");
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo loại tính cách");
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(model);
            }
        }

        [HttpGet]
        [Route("Admin/GetPersonalityType/{id}")]
        public async Task<IActionResult> GetPersonalityType(Guid id)
        {
            try
            {
                _logger.LogInformation("Getting personality type with ID: {Id}", id);

                var personalityType = await _personalityTypeService.GetPersonalityTypeByIdAsync(id);

                if (personalityType == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy loại tính cách" });
                }

                return Json(new { success = true, data = personalityType });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personality type: {Id}", id);
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi tải dữ liệu",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditPersonalityType(Guid id)
        {
            try
            {
                var personalityType = await _personalityTypeService.GetPersonalityTypeByIdAsync(id);

                if (personalityType == null)
                {
                    TempData["Error"] = "Không tìm thấy loại tính cách";
                    return RedirectToAction("PersonalityTypes");
                }

                var model = new UpdatePersonalityTypeViewModel
                {
                    TypeId = personalityType.TypeId,
                    CategoryId = personalityType.CategoryId,
                    TypeCode = personalityType.TypeCode,
                    TypeName = personalityType.TypeName,
                    TypeNickname = personalityType.TypeNickname,
                    Description = personalityType.Description,
                    StrengthsText = Helper.ConvertJsonArrayToText(personalityType.Strengths),
                    WeaknessesText = Helper.ConvertJsonArrayToText(personalityType.Weaknesses),
                    CareerPathsText = Helper.ConvertJsonArrayToText(personalityType.CareerPaths),
                    FamousPersonsText = Helper.ConvertJsonArrayToText(personalityType.FamousPersons),
                    IconClass = personalityType.IconClass,
                    ColorCode = personalityType.ColorCode,
                    ImageUrl = personalityType.ImageUrl
                };

                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading personality type for edit: {Id}", id);
                TempData["Error"] = "Có lỗi xảy ra";
                return RedirectToAction("PersonalityTypes");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPersonalityType(UpdatePersonalityTypeViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }

                var success = await _personalityTypeService.UpdatePersonalityTypeAsync(model);

                if (success)
                {
                    TempData["Success"] = $"Đã cập nhật loại tính cách {model.TypeCode} thành công!";
                    return RedirectToAction("PersonalityTypes");
                }
                else
                {
                    ModelState.AddModelError("", "Không tìm thấy loại tính cách hoặc có lỗi xảy ra");
                    var categories = await _testManagementService.GetTestCategoriesAsync();
                    ViewBag.Categories = categories;
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating personality type: {Id}", model.TypeId);
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật");
                var categories = await _testManagementService.GetTestCategoriesAsync();
                ViewBag.Categories = categories;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePersonalityType(Guid id)
        {
            try
            {
                var success = await _personalityTypeService.DeletePersonalityTypeAsync(id);

                if (success)
                {
                    TempData["Success"] = "Đã xóa loại tính cách thành công!";
                }
                else
                {
                    TempData["Error"] = "Không tìm thấy loại tính cách";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting personality type: {Id}", id);
                TempData["Error"] = "Có lỗi xảy ra khi xóa loại tính cách";
            }

            return RedirectToAction("PersonalityTypes");
        }

        #endregion

        #region VARK Styles Management

        [HttpGet]
        public async Task<IActionResult> VARKStyles(int page = 1, string? searchTerm = null)
        {
            try
            {
                var pageSize = 10;
                var model = await _varkStyleService.GetVARKStylesAsync(page, pageSize, searchTerm);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading VARK styles page");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải danh sách VARK styles";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetVARKStyle(Guid id)
        {
            try
            {
                var varkStyle = await _varkStyleService.GetVARKStyleByIdAsync(id);

                if (varkStyle == null)
                {
                    return Json(new { success = false, message = "VARK style not found" });
                }

                return Json(new { success = true, data = varkStyle });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK style {Id}", id);
                return Json(new { success = false, message = "Error loading VARK style" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateVARKStyle([FromBody] CreateVARKStyleViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Invalid data" });
                }

                var success = await _varkStyleService.CreateVARKStyleAsync(model);

                if (success)
                {
                    return Json(new { success = true, message = "VARK style created successfully" });
                }

                return Json(new { success = false, message = "Failed to create VARK style. Code may already exist." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating VARK style");
                return Json(new { success = false, message = "Error creating VARK style" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateVARKStyle([FromBody] UpdateVARKStyleViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Invalid data" });
                }

                var success = await _varkStyleService.UpdateVARKStyleAsync(model);

                if (success)
                {
                    return Json(new { success = true, message = "VARK style updated successfully" });
                }

                return Json(new { success = false, message = "Failed to update VARK style" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating VARK style");
                return Json(new { success = false, message = "Error updating VARK style" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVARKStyle(Guid id)
        {
            try
            {
                var success = await _varkStyleService.DeleteVARKStyleAsync(id);

                if (success)
                {
                    return Json(new { success = true, message = "VARK style deleted successfully" });
                }

                return Json(new { success = false, message = "Failed to delete VARK style" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting VARK style");
                return Json(new { success = false, message = "Error deleting VARK style" });
            }
        }

        #endregion
    }
}