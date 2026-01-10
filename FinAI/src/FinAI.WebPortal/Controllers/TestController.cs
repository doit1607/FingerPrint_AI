using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Services;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers
{
    public class TestController : Controller
    {
        private readonly ITestManagementService _testManagementService;
        private readonly ILogger<TestController> _logger;

        public TestController(
            ITestManagementService testManagementService,
            ILogger<TestController> logger) 
        {
            _testManagementService = testManagementService;
            _logger = logger; 
        }

        /// <summary>
        /// Hiển thị danh sách tất cả bài test (Tests.cshtml)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Tests()
        {
            _logger.LogInformation("Tests listing page accessed");
            return View();
        }

        /// <summary>
        /// API lấy danh sách tests với filter
        /// </summary>
        [HttpGet]
        [Route("Test/GetTests")]
        public async Task<IActionResult> GetTests(
            [FromQuery] string? category = null,
            [FromQuery] bool? includeInactive = false)
        {
            try
            {
                _logger.LogInformation("GetTests API called with category: {Category}", category);

                // Lấy tất cả tests từ service
                var testsResult = await _testManagementService.GetTestsAsync(
                    page: 1,
                    pageSize: 100, // Lấy nhiều để hiển thị hết
                    searchTerm: "",
                    categoryFilter: category ?? "All",
                    statusFilter: includeInactive == true ? "All" : "Active",
                    difficultyFilter: "All"
                );

                if (testsResult == null || !testsResult.Tests.Any())
                {
                    return Json(new
                    {
                        success = true,
                        message = "Không tìm thấy bài test nào",
                        data = new List<object>()
                    });
                }

                // Map sang format cho frontend
                var tests = testsResult.Tests.Select(t => new
                {
                    id = t.Id,
                    title = t.Title,
                    description = t.Description,
                    category = MapCategoryToCode(t.Category),
                    categoryName = t.Category,
                    icon = GetCategoryIcon(t.Category),
                    duration = t.Duration.ToString(),
                    questions = t.QuestionCount.ToString(),
                    difficulty = t.Difficulty,
                    completed = false, // TODO: Get from user session
                    progress = 0, // TODO: Get from user session
                    featured = t.CompletionRate > 50 // Featured nếu completion rate > 50%
                }).ToList();

                return Json(new
                {
                    success = true,
                    message = "Success",
                    totalTests = tests.Count,
                    data = tests
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tests");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi tải danh sách bài test",
                    data = new List<object>()
                });
            }
        }

        /// <summary>
        /// API lấy test categories
        /// </summary>
        [HttpGet]
        [Route("Test/GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _testManagementService.GetCategoriesAsync();

                var result = categories.Select(c => new
                {
                    code = c.CategoryCode,
                    name = c.CategoryName,
                    icon = c.Icon ?? "📝",
                    count = 0 // TODO: Get test count per category
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra",
                    data = new List<object>()
                });
            }
        }

        /// <summary>
        /// Trang làm bài test (existing method)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index(int? testId)
        {
            _logger.LogInformation("Index called with testId: {TestId}", testId); 
            
            if (!testId.HasValue || testId.Value <= 0)
            {
                _logger.LogWarning("Invalid or missing testId in Index");
                TempData["ErrorMessage"] = "Test ID không hợp lệ. Vui lòng chọn test từ danh sách.";
                return RedirectToAction("Tests");
            }

            var testExists = await _testManagementService.GetTestByIdAsync(testId.Value);
            if (testExists == null)
            {
                _logger.LogWarning("Test not found with ID: {TestId}", testId);
                TempData["ErrorMessage"] = $"Không tìm thấy test với ID: {testId}";
                return RedirectToAction("Tests");
            }

            var questions = await _testManagementService.GetQuestionsByTestIdAsync(testId.Value);
            
            ViewBag.TestId = testId;
            ViewBag.TestTitle = testExists.Title;
            ViewBag.TotalQuestions = questions?.Count ?? 0;
            
            if (questions == null || !questions.Any())
            {
                _logger.LogWarning("No questions found for test {TestId}", testId);
                ViewBag.WarningMessage = "Test này chưa có câu hỏi. Vui lòng thêm câu hỏi trước khi làm bài.";
            }

            return View(questions ?? new List<QuestionDetailViewModel>());
        }

        /// <summary>
        /// API lấy questions của test (existing method)
        /// </summary>
        [HttpGet]
        [Route("Test/GetQuestions")]
        public async Task<IActionResult> GetQuestions([FromQuery] int testId)
        {
            _logger.LogInformation("GetQuestions API called with testId: {TestId}", testId);
            
            if (testId <= 0)
            {
                _logger.LogWarning("Invalid testId received: {TestId}", testId);
                return Json(new { 
                    success = false, 
                    message = "TestId không hợp lệ",
                    data = new List<object>()
                });
            }

            var questions = await _testManagementService.GetQuestionsByTestIdAsync(testId);
            
            _logger.LogInformation("Found {Count} questions for testId {TestId}", questions?.Count ?? 0, testId);
            
            if (questions == null || !questions.Any())
            {
                return Json(new { 
                    success = false, 
                    message = $"Không tìm thấy câu hỏi cho test ID: {testId}",
                    data = new List<object>()
                });
            }

            var result = questions.Select(q => new
            {
                questionId = q.QuestionId,
                questionText = q.QuestionText,
                questionCategory = q.QuestionCategory,
                questionType = q.QuestionType,
                displayOrder = q.DisplayOrder,
                isRequired = q.IsRequired,
                isActive = q.IsActive,
                options = q.AnswerOptions.Select(a => new
                {
                    optionId = a.OptionId,
                    optionText = a.OptionText,
                    optionValue = a.OptionValue,
                    pointValue = a.PointValue,
                    scoreDimension = a.ScoreDimension,
                    displayOrder = a.DisplayOrder
                }).OrderBy(a => a.displayOrder).ToList()
            }).OrderBy(q => q.displayOrder).ToList();

            return Json(new { 
                success = true, 
                message = "Success",
                totalQuestions = result.Count,
                data = result
            });
        }

        /// <summary>
        /// API submit kết quả test
        /// </summary>
        [HttpPost]
        [Route("Test/SubmitTest")]
        public async Task<IActionResult> SubmitTest([FromBody] SubmitTestRequest request)
        {
            _logger.LogInformation("SubmitTest called for testId: {TestId}", request.TestId);
            
            try
            {
                if (request.TestId <= 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Test ID không hợp lệ"
                    });
                }

                if (request.Answers == null || !request.Answers.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Vui lòng trả lời ít nhất một câu hỏi"
                    });
                }

                // TODO: Implement save test result logic
                // - Create TestSession
                // - Save UserAnswers
                // - Calculate scores
                // - Generate result

                _logger.LogInformation(
                    "Test {TestId} submitted with {AnswerCount} answers, time spent: {TimeSpent}s",
                    request.TestId,
                    request.Answers.Count,
                    request.TimeSpent
                );

                return Json(new
                {
                    success = true,
                    message = "Đã nộp bài thành công",
                    resultId = 0, // TODO: Return actual result ID
                    score = 0 // TODO: Return calculated score
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting test");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi nộp bài"
                });
            }
        }

        /// <summary>
        /// API lấy tiến độ làm bài của user
        /// </summary>
        [HttpGet]
        [Route("Test/GetUserProgress")]
        public async Task<IActionResult> GetUserProgress([FromQuery] int? userId)
        {
            try
            {
                if (!userId.HasValue || userId.Value <= 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User ID không hợp lệ",
                        data = new List<object>()
                    });
                }

                // TODO: Implement get user progress from database
                // Get TestSessions for user
                
                return Json(new
                {
                    success = true,
                    message = "Success",
                    data = new List<object>() // TODO: Return actual progress data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user progress");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra",
                    data = new List<object>()
                });
            }
        }

        #region Helper Methods

        /// <summary>
        /// Map category name to code for frontend
        /// </summary>
        private string MapCategoryToCode(string categoryName)
        {
            return categoryName.ToLower() switch
            {
                "tính cách" or "personality" => "personality",
                "nghề nghiệp" or "career" => "career",
                "trí tuệ" or "intelligence" => "intelligence",
                "cảm xúc" or "emotional" => "emotional",
                "kỹ năng" or "skills" => "skills",
                _ => "general"
            };
        }

        /// <summary>
        /// Get icon for category
        /// </summary>
        private string GetCategoryIcon(string categoryName)
        {
            return categoryName.ToLower() switch
            {
                "tính cách" or "personality" => "🧠",
                "nghề nghiệp" or "career" => "🎯",
                "trí tuệ" or "intelligence" => "🧩",
                "cảm xúc" or "emotional" => "💝",
                "kỹ năng" or "skills" => "⭐",
                _ => "📝"
            };
        }

        #endregion
    }

    #region Request Models

    public class SubmitTestRequest
    {
        public int TestId { get; set; }
        public int? UserId { get; set; }
        public Dictionary<int, int> Answers { get; set; } = new();
        public int TimeSpent { get; set; }
    }

    #endregion
}
