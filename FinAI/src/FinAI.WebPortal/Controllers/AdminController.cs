using System.Text.Json;
using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;

namespace FinAI.WebPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IServiceManagementService _serviceManagementService;
        private readonly IBlogManagementService _blogManagementService;
        private readonly ITestManagementService _testManagementService;
        private readonly FinAIDbContext _context;

        public AdminController(
            IUserManagementService userManagementService,
            IServiceManagementService serviceManagementService,
            IBlogManagementService blogManagementService,
            ITestManagementService testManagementService,
            FinAIDbContext context)
        {
            _userManagementService = userManagementService;
            _serviceManagementService = serviceManagementService;
            _blogManagementService = blogManagementService;
            _testManagementService = testManagementService;
            _context = context;
        }

        // ===== VIEW ACTIONS =====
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

        public async Task<IActionResult> Services(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All")
        {
            var model = await _serviceManagementService.GetServicesAsync(page, 10, searchTerm, categoryFilter, statusFilter);

            return View(model);
        }


        public IActionResult Transactions()
        {
            return View();
        }

        public IActionResult Blogs()
        {
            return View();
        }

        public IActionResult AIChat()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        // ===== USER MANAGEMENT API ENDPOINTS =====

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
        public async Task<IActionResult> DeleteUser([FromBody] int id)
        {
            if (id <= 0)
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
        public async Task<IActionResult> ToggleUserStatus([FromBody] int id)
        {
            if (id <= 0)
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
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new { success = true, data = user });
        }

        [HttpGet]
        [Route("Admin/GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(int page = 1, string searchTerm = "", string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(page, 10, searchTerm, roleFilter, statusFilter);
            return Json(new { success = true, data = model });
        }

        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllServices()
        {
            try
            {
                // ✅ Dùng service thay vì _context
                var model = await _serviceManagementService.GetServicesAsync(1, 1000, "", "All", "All");

                var result = model.Services.Select(s => new
                {
                    ServiceId = s.Id,
                    ServiceName = s.Name,
                    ServiceSlug = GenerateSlug(s.Name),
                    Description = s.Description,
                    IconClass = s.IconClass,
                    Price = s.Price,
                    Currency = s.PricingModel, // Hoặc hardcode "VNĐ"
                    Features = s.Features ?? new List<string>(),
                    IsPopular = false, // Mock data không có field này
                    IsActive = s.Status == "Active",
                    DisplayOrder = 0,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt ?? s.CreatedAt,
                    FormattedPrice = $"{s.Price:N0} {s.PricingModel}",
                    FeatureCount = s.Features?.Count ?? 0,
                    Status = s.Status
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải dữ liệu dịch vụ",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết một service
        /// GET: /Admin/GetServiceDetail/{id}
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetServiceDetail(int id)
        {
            try
            {
                var service = await _serviceManagementService.GetServiceByIdAsync(id);

                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                var result = new
                {
                    ServiceId = service.Id,
                    ServiceName = service.Name,
                    ServiceSlug = GenerateSlug(service.Name),
                    Description = service.Description,
                    IconClass = service.IconClass,
                    Price = service.Price,
                    Currency = service.PricingModel,
                    Features = service.Features ?? new List<string>(),
                    FeaturesRaw = string.Join(";", service.Features ?? new List<string>()),
                    IsPopular = false,
                    IsActive = service.Status == "Active",
                    DisplayOrder = 0,
                    CreatedAt = service.CreatedAt,
                    UpdatedAt = service.UpdatedAt ?? service.CreatedAt
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải chi tiết dịch vụ",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Tạo service mới
        /// POST: /Admin/CreateNewService
        /// </summary>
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

                var slug = GenerateSlug(model.ServiceName);

                var service = new FinAI.Infrastructure.Models.Service
                {
                    ServiceName = model.ServiceName,
                    ServiceSlug = slug,
                    Description = model.Description,
                    IconClass = model.IconClass ?? "⭐",
                    Price = model.Price,
                    Currency = model.Currency ?? "VNĐ",
                    Features = ConvertFeaturesToJson(model.Features),
                    IsPopular = model.IsPopular,
                    IsActive = true,
                    DisplayOrder = model.DisplayOrder,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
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
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tạo dịch vụ",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Cập nhật service
        /// PUT: /Admin/UpdateExistingService/{id}
        /// </summary>
        [HttpPut]
        [Route("Admin/UpdateExistingService/{id}")]
        public async Task<IActionResult> UpdateExistingService(int id, [FromBody] UpdateServiceDto model)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.ServiceName = model.ServiceName;
                service.ServiceSlug = GenerateSlug(model.ServiceName);
                service.Description = model.Description;
                service.IconClass = model.IconClass ?? service.IconClass;
                service.Price = model.Price;
                service.Currency = model.Currency ?? service.Currency;
                service.Features = ConvertFeaturesToJson(model.Features);
                service.IsPopular = model.IsPopular;
                service.DisplayOrder = model.DisplayOrder;
                service.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật dịch vụ thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi cập nhật dịch vụ",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Xóa service
        /// DELETE: /Admin/DeleteExistingService/{id}
        /// </summary>
        [HttpDelete]
        [Route("Admin/DeleteExistingService/{id}")]
        public async Task<IActionResult> DeleteExistingService(int id)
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
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi xóa dịch vụ",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Bật/tắt trạng thái active của service
        /// POST: /Admin/ToggleServiceActiveStatus/{id}
        /// </summary>
        [HttpPost]
        [Route("Admin/ToggleServiceActiveStatus/{id}")]
        public async Task<IActionResult> ToggleServiceActiveStatus(int id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.IsActive = !service.IsActive;
                service.UpdatedAt = DateTime.Now;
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
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi thay đổi trạng thái",
                    error = ex.Message
                });
            }
        }

        // ===== DASHBOARD STATISTICS =====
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
                        timestamp = DateTime.Now
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        private string ConvertFeaturesToJson(List<string> features)
        {
            if (features == null || !features.Any())
            {
                return "[]";
            }

            return JsonSerializer.Serialize(features);
        }

        private string GenerateSlug(string text)
        {
            text = text.ToLower().Trim();
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\-]", "");
            return text;
        }

        // ===== BLOG MANAGEMENT =====

        [HttpPost]
        [Route("Admin/CreateBlogPost")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.CreateBlogPostAsync(model);
            return Json(new { success = result, message = result ? "Blog post created successfully" : "Failed to create blog post" });
        }

        [HttpPost]
        [Route("Admin/UpdateBlogPost")]
        public async Task<IActionResult> UpdateBlogPost([FromBody] EditBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.UpdateBlogPostAsync(model);
            return Json(new { success = result, message = result ? "Blog post updated successfully" : "Failed to update blog post" });
        }

        [HttpPost]
        [Route("Admin/DeleteBlogPost")]
        public async Task<IActionResult> DeleteBlogPost(int id)
        {
            var result = await _blogManagementService.DeleteBlogPostAsync(id);
            return Json(new { success = result, message = result ? "Blog post deleted successfully" : "Failed to delete blog post" });
        }

        [HttpPost]
        [Route("Admin/ToggleFeatured")]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var result = await _blogManagementService.ToggleFeaturedAsync(id);
            return Json(new { success = result, message = result ? "Featured status updated" : "Failed to update featured status" });
        }

        [HttpPost]
        [Route("Admin/PublishBlogPost")]
        public async Task<IActionResult> PublishBlogPost(int id)
        {
            var result = await _blogManagementService.PublishBlogPostAsync(id);
            return Json(new { success = result, message = result ? "Blog post published successfully" : "Failed to publish blog post" });
        }

        [HttpGet]
        [Route("Admin/GetBlogPost/{id}")]
        public async Task<IActionResult> GetBlogPost(int id)
        {
            var post = await _blogManagementService.GetBlogPostByIdAsync(id);
            if (post == null)
                return Json(new { success = false, message = "Blog post not found" });

            return Json(new { success = true, data = post });
        }

        // ===== TEST MANAGEMENT =====

        [HttpGet]
        [Route("Admin/GetAllTests")]
        public async Task<IActionResult> Tests(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All", string difficultyFilter = "All")
        {
            var model = await _testManagementService.GetTestsAsync(page, 12, searchTerm, categoryFilter, statusFilter, difficultyFilter);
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
                    message = result ? "Tạo bài test thành công!" : "Không thể tạo bài test. Vui lòng thử lại."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Admin/Tests/Update/{id}")]
        public async Task<IActionResult> UpdateTest(int id, [FromBody] UpdateTestViewModel model)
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
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Admin/Tests/Delete/{id}")]
        public async Task<IActionResult> DeleteTest(int id)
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
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/Tests/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleTestStatus(int id)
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
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/GetTest/{id}")]
        public async Task<IActionResult> GetTest(int id)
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
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/GetCategories")]
        public async Task<IActionResult> GetTestCategories()
        {
            try
            {
                var categories = await _testManagementService.GetCategoriesAsync();
                return Json(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpGet]
        [Route("Admin/Tests/Details/{id}")]
        public async Task<IActionResult> TestDetail(int id, int page = 1, string searchTerm = "", string categoryFilter = "All")
        {
            try
            {
                var model = await _testManagementService.GetTestDetailAsync(id, page, 20, searchTerm, categoryFilter);
                if (model == null)
                    return NotFound();

                return View("TestDetail", model);
            }
            catch (Exception)
            {
                return RedirectToAction("Tests");
            }
        }

        // ===== MESSAGES =====

        [HttpGet]
        public IActionResult Messages()
        {
            var model = new MessageViewModel
            {
                Conversations = new List<ConversationDto>
                {
                    new ConversationDto
                    {
                        Id = 1,
                        UserId = 101,
                        UserName = "Nguyễn Văn A",
                        UserAvatar = "https://via.placeholder.com/50",
                        LastMessage = "Chào admin, tôi cần hỗ trợ về dịch vụ AI Advisor",
                        LastMessageTime = DateTime.Now.AddMinutes(-5),
                        UnreadCount = 2,
                        IsOnline = true,
                        Messages = new List<MessageDto>
                        {
                            new MessageDto
                            {
                                Id = 1,
                                SenderId = 101,
                                SenderName = "Nguyễn Văn A",
                                Content = "Xin chào admin!",
                                SentAt = DateTime.Now.AddHours(-2),
                                IsRead = true,
                                IsSentByAdmin = false
                            },
                            new MessageDto
                            {
                                Id = 2,
                                SenderId = 1,
                                SenderName = "Admin",
                                Content = "Chào bạn! Tôi có thể giúp gì cho bạn?",
                                SentAt = DateTime.Now.AddHours(-2).AddMinutes(2),
                                IsRead = true,
                                IsSentByAdmin = true
                            },
                            new MessageDto
                            {
                                Id = 3,
                                SenderId = 101,
                                SenderName = "Nguyễn Văn A",
                                Content = "Tôi cần hỗ trợ về dịch vụ AI Advisor",
                                SentAt = DateTime.Now.AddMinutes(-5),
                                IsRead = false,
                                IsSentByAdmin = false
                            }
                        }
                    }
                },
                UnreadCount = 3
            };

            model.ActiveConversation = model.Conversations.FirstOrDefault();
            return View(model);
        }

        // ===== QUESTION MANAGEMENT =====

        [HttpGet]
        [Route("Admin/Questions/Get/{id}")]
        public async Task<IActionResult> GetQuestion(int id)
        {
            try
            {
                var question = await _testManagementService.GetQuestionByIdAsync(id);
                if (question == null)
                    return Json(new { success = false, message = "Không tìm thấy câu hỏi" });

                return Json(new { success = true, data = question });
            }
            catch (Exception ex)
            {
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

                var questionId = await _testManagementService.CreateQuestionAsync(model);
                return Json(new
                {
                    success = questionId > 0,
                    questionId,
                    message = questionId > 0 ? "Tạo câu hỏi thành công!" : "Không thể tạo câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPut]
        [Route("Admin/Questions/Update/{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] UpdateQuestionViewModel model)
        {
            try
            {
                model.QuestionId = id;
                var result = await _testManagementService.UpdateQuestionAsync(model);
                return Json(new
                {
                    success = result,
                    message = result ? "Cập nhật câu hỏi thành công!" : "Không thể cập nhật câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpDelete]
        [Route("Admin/Questions/Delete/{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            try
            {
                var result = await _testManagementService.DeleteQuestionAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã xóa câu hỏi!" : "Không thể xóa câu hỏi."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        [Route("Admin/Questions/ToggleStatus/{id}")]
        public async Task<IActionResult> ToggleQuestionStatus(int id)
        {
            try
            {
                var result = await _testManagementService.ToggleQuestionStatusAsync(id);
                return Json(new
                {
                    success = result,
                    message = result ? "Đã thay đổi trạng thái!" : "Không thể thay đổi trạng thái."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }
    }
}