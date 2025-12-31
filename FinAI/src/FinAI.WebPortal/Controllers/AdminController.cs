using Microsoft.AspNetCore.Mvc;
using Services;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IServiceManagementService _serviceManagementService;
        private readonly IBlogManagementService _blogManagementService;
        private readonly IMBTIQuestionService _mbtiQuestionService;

        public AdminController(
            IUserManagementService userManagementService,
            IServiceManagementService serviceManagementService,
            IBlogManagementService blogManagementService,
            IMBTIQuestionService mbtiQuestionService)
        {
            _userManagementService = userManagementService;
            _serviceManagementService = serviceManagementService;
            _blogManagementService = blogManagementService;
            _mbtiQuestionService = mbtiQuestionService;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Analytics()
        {
            return View();
        }

        public IActionResult Users()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Subscriptions()
        {
            return View();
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

        // User Management Methods
        [HttpGet]
        public async Task<IActionResult> Users(int page = 1, string searchTerm = "", string roleFilter = "All", string statusFilter = "All")
        {
            var model = await _userManagementService.GetUsersAsync(page, 10, searchTerm, roleFilter, statusFilter);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _userManagementService.CreateUserAsync(model);
            return Json(new { success = result, message = result ? "User created successfully" : "Failed to create user" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser([FromBody] EditUserViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _userManagementService.UpdateUserAsync(model);
            return Json(new { success = result, message = result ? "User updated successfully" : "Failed to update user" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userManagementService.DeleteUserAsync(id);
            return Json(new { success = result, message = result ? "User deleted successfully" : "Failed to delete user" });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var result = await _userManagementService.ToggleUserStatusAsync(id);
            return Json(new { success = result, message = result ? "Status updated successfully" : "Failed to update status" });
        }

        [HttpGet]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userManagementService.GetUserByIdAsync(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new { success = true, data = user });
        }

        // Service Management Methods
        [HttpGet]
        public async Task<IActionResult> Services(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All")
        {
            var model = await _serviceManagementService.GetServicesAsync(page, 10, searchTerm, categoryFilter, statusFilter);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateService([FromBody] CreateServiceViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _serviceManagementService.CreateServiceAsync(model);
            return Json(new { success = result, message = result ? "Service created successfully" : "Failed to create service" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateService([FromBody] EditServiceViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _serviceManagementService.UpdateServiceAsync(model);
            return Json(new { success = result, message = result ? "Service updated successfully" : "Failed to update service" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteService(int id)
        {
            var result = await _serviceManagementService.DeleteServiceAsync(id);
            return Json(new { success = result, message = result ? "Service deleted successfully" : "Failed to delete service" });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleServiceStatus(int id)
        {
            var result = await _serviceManagementService.ToggleServiceStatusAsync(id);
            return Json(new { success = result, message = result ? "Status updated successfully" : "Failed to update status" });
        }

        [HttpGet]
        public async Task<IActionResult> GetService(int id)
        {
            var service = await _serviceManagementService.GetServiceByIdAsync(id);
            if (service == null)
                return Json(new { success = false, message = "Service not found" });

            return Json(new { success = true, data = service });
        }

        // Blog Management Methods
        [HttpGet]
        public async Task<IActionResult> Blogs(int page = 1, string searchTerm = "", string categoryFilter = "All", string statusFilter = "All", string sortBy = "Latest")
        {
            var model = await _blogManagementService.GetBlogPostsAsync(page, 12, searchTerm, categoryFilter, statusFilter, sortBy);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.CreateBlogPostAsync(model);
            return Json(new { success = result, message = result ? "Blog post created successfully" : "Failed to create blog post" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBlogPost([FromBody] EditBlogPostViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _blogManagementService.UpdateBlogPostAsync(model);
            return Json(new { success = result, message = result ? "Blog post updated successfully" : "Failed to update blog post" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBlogPost(int id)
        {
            var result = await _blogManagementService.DeleteBlogPostAsync(id);
            return Json(new { success = result, message = result ? "Blog post deleted successfully" : "Failed to delete blog post" });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var result = await _blogManagementService.ToggleFeaturedAsync(id);
            return Json(new { success = result, message = result ? "Featured status updated" : "Failed to update featured status" });
        }

        [HttpPost]
        public async Task<IActionResult> PublishBlogPost(int id)
        {
            var result = await _blogManagementService.PublishBlogPostAsync(id);
            return Json(new { success = result, message = result ? "Blog post published successfully" : "Failed to publish blog post" });
        }

        [HttpGet]
        public async Task<IActionResult> GetBlogPost(int id)
        {
            var post = await _blogManagementService.GetBlogPostByIdAsync(id);
            if (post == null)
                return Json(new { success = false, message = "Blog post not found" });

            return Json(new { success = true, data = post });
        }

        // MBTI Question Management Methods
        [HttpGet]
        public async Task<IActionResult> MBTIQuestions(int page = 1, string searchTerm = "", string dimensionFilter = "All")
        {
            var model = await _mbtiQuestionService.GetQuestionsAsync(page, 20, searchTerm, dimensionFilter);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMBTIQuestion([FromBody] CreateMBTIQuestionViewModel model)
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

                var result = await _mbtiQuestionService.CreateQuestionAsync(model);
                return Json(new { 
                    success = result, 
                    message = result ? "Tạo câu hỏi thành công!" : "Không thể tạo câu hỏi. Vui lòng kiểm tra lại dữ liệu đầu vào." 
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMBTIQuestion([FromBody] EditMBTIQuestionViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid data" });

            var result = await _mbtiQuestionService.UpdateQuestionAsync(model);
            return Json(new { success = result, message = result ? "Question updated successfully" : "Failed to update question" });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMBTIQuestion(int id)
        {
            var result = await _mbtiQuestionService.DeleteQuestionAsync(id);
            return Json(new { success = result, message = result ? "Question deleted successfully" : "Failed to delete question" });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleMBTIQuestionStatus(int id)
        {
            var result = await _mbtiQuestionService.ToggleQuestionStatusAsync(id);
            return Json(new { success = result, message = result ? "Status updated successfully" : "Failed to update status" });
        }

        [HttpGet]
        public async Task<IActionResult> GetMBTIQuestion(int id)
        {
            var question = await _mbtiQuestionService.GetQuestionByIdAsync(id);
            if (question == null)
                return Json(new { success = false, message = "Question not found" });

            return Json(new { success = true, data = question });
        }

        [HttpPost]
        public async Task<IActionResult> ReorderMBTIQuestions([FromBody] List<int> questionIds)
        {
            var result = await _mbtiQuestionService.ReorderQuestionsAsync(questionIds);
            return Json(new { success = result, message = result ? "Questions reordered successfully" : "Failed to reorder questions" });
        }

        [HttpGet]
        public IActionResult Messages()
        {
            // Mock data for UI demonstration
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
                    },
                    new ConversationDto
                    {
                        Id = 2,
                        UserId = 102,
                        UserName = "Trần Thị B",
                        UserAvatar = "https://via.placeholder.com/50",
                        LastMessage = "Cảm ơn admin đã hỗ trợ!",
                        LastMessageTime = DateTime.Now.AddHours(-1),
                        UnreadCount = 0,
                        IsOnline = false,
                        Messages = new List<MessageDto>()
                    },
                    new ConversationDto
                    {
                        Id = 3,
                        UserId = 103,
                        UserName = "Lê Văn C",
                        UserAvatar = "https://via.placeholder.com/50",
                        LastMessage = "Tôi muốn nâng cấp gói dịch vụ",
                        LastMessageTime = DateTime.Now.AddHours(-3),
                        UnreadCount = 1,
                        IsOnline = true,
                        Messages = new List<MessageDto>()
                    }
                },
                UnreadCount = 3
            };

            model.ActiveConversation = model.Conversations.FirstOrDefault();
            
            return View(model);
        }
    }
}
