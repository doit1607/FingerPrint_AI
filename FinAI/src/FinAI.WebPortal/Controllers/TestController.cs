using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Services;

namespace FinAI.WebPortal.Controllers
{
    public class TestController : Controller
    {
        private readonly ITestManagementService _testManagementService;
        private readonly ILogger<TestController> _logger; // ✅ THÊM dòng này

        public TestController(
            ITestManagementService testManagementService,
            ILogger<TestController> logger) // ✅ THÊM parameter
        {
            _testManagementService = testManagementService;
            _logger = logger; // ✅ THÊM dòng này
        }

        public async Task<IActionResult> Index(int? testId)
        {
            _logger.LogInformation("Index called with testId: {TestId}", testId); // ✅ Log thêm
            
            // ✅ Validate và redirect nếu thiếu testId
            if (!testId.HasValue || testId.Value <= 0)
            {
                _logger.LogWarning("Invalid or missing testId in Index");
                TempData["ErrorMessage"] = "Test ID không hợp lệ. Vui lòng chọn test từ danh sách.";
                return RedirectToAction("Index", "Admin", new { area = "" });
            }

            // Kiểm tra test có tồn tại không
            var testExists = await _testManagementService.GetTestByIdAsync(testId.Value);
            if (testExists == null)
            {
                _logger.LogWarning("Test not found with ID: {TestId}", testId);
                TempData["ErrorMessage"] = $"Không tìm thấy test với ID: {testId}";
                return RedirectToAction("Index", "Admin");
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

            return View(questions ?? new List<FinAI.ViewModels.QuestionDetailViewModel>());
        }

        // API endpoint để lấy questions dưới dạng JSON cho JavaScript
        [HttpGet]
        [Route("Test/GetQuestions")]
        public async Task<IActionResult> GetQuestions([FromQuery] int testId)
        {
            // ✅ Log để debug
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

        // API endpoint để submit test
        [HttpPost]
        [Route("Test/SubmitTest")]
        public async Task<IActionResult> SubmitTest([FromBody] SubmitTestRequest request)
        {
            _logger.LogInformation("SubmitTest called for userId: {UserId}", request.UserId);
            
            // TODO: Implement test submission logic
            return Json(new { 
                success = false, 
                message = "API chưa được implement" 
            });
        }
    }

    public class SubmitTestRequest
    {
        public int? UserId { get; set; }
        public Dictionary<int, int> Answers { get; set; } = new();
        public int TimeSpent { get; set; }
    }
}
