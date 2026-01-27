using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using FinAI.Services;
using FinAI.ViewModels;

namespace FinAI.WebPortal.Controllers
{
    public class TestController : Controller
    {
        private readonly ITestManagementService _testManagementService;
        private readonly IQuestionManagementService _questionManagementService;
        private readonly ITestService _testService;
        private readonly IVarkStyleService _varkStyleService;
        private readonly ILogger<TestController> _logger;

        public TestController(
            ITestManagementService testManagementService,
            IQuestionManagementService questionManagementService,
            ITestService testService,
            IVarkStyleService varkStyleService,
            ILogger<TestController> logger)
        {
            _testManagementService = testManagementService;
            _questionManagementService = questionManagementService;
            _testService = testService;
            _varkStyleService = varkStyleService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Tests()
        {
            return View();
        }

        [HttpGet]
        [Route("Test/GetTests")]
        public async Task<IActionResult> GetTests( [FromQuery] string? category = null, [FromQuery] bool? includeInactive = false)
        {
            try
            {
                _logger.LogInformation("GetTests API called with category: {Category}", category);

                var testsResult = await _testManagementService.GetTestsAsync(
                    page: 1,
                    pageSize: 100,
                    searchTerm: "",
                    categoryFilter: category ?? "All"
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

                var filteredTests = includeInactive == true
                    ? testsResult.Tests
                    : testsResult.Tests.Where(t => t.IsActive);

                var tests = filteredTests.Select(t => new
                {
                    id = t.Id,
                    title = t.TestName,
                    description = t.Description,
                    category = MapCategoryToCode(t.CategoryName),
                    categoryName = t.CategoryName,
                    icon = GetCategoryIcon(t.CategoryName),
                    duration = (t.DurationMinutes ?? 0).ToString(),
                    questions = t.TotalQuestions.ToString(),
                    isActive = t.IsActive,
                    completed = false,
                    progress = 0,
                    featured = t.CompletionRate > 50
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

        [HttpGet]
        [Route("Test/GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _testManagementService.GetTestCategoriesAsync();

                var result = categories.Select(c => new
                {
                    code = c.CategoryCode,
                    name = c.CategoryName,
                    count = 0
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

        [HttpGet]
        public async Task<IActionResult> Index(Guid? testId)
        {
            if (!testId.HasValue || testId.Value == Guid.Empty)
            {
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

            var questions = await _questionManagementService.GetQuestionsByTestIdAsync(testId.Value);

            ViewBag.TestId = testId;
            ViewBag.TestTitle = testExists.TestName;
            ViewBag.TotalQuestions = questions?.Count ?? 0;

            if (questions == null || !questions.Any())
            {
                _logger.LogWarning("No questions found for test {TestId}", testId);
                ViewBag.WarningMessage = "Test này chưa có câu hỏi. Vui lòng thêm câu hỏi trước khi làm bài.";
            }

            return View(questions ?? new List<QuestionDetailViewModel>());
        }

        [HttpGet]
        [Route("Test/GetQuestions")]
        public async Task<IActionResult> GetQuestions([FromQuery] Guid testId)
        {
            _logger.LogInformation("GetQuestions API called with testId: {TestId}", testId);

            if (testId == Guid.Empty)
            {
                _logger.LogWarning("Invalid testId received: {TestId}", testId);
                return Json(new
                {
                    success = false,
                    message = "TestId không hợp lệ",
                    data = new List<object>()
                });
            }

            var questions = await _questionManagementService.GetQuestionsByTestIdAsync(testId);

            _logger.LogInformation("Found {Count} questions for testId {TestId}", questions?.Count ?? 0, testId);

            if (questions == null || !questions.Any())
            {
                return Json(new
                {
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

            return Json(new
            {
                success = true,
                message = "Success",
                totalQuestions = result.Count,
                data = result
            });
        }

        [HttpPost]
        [Route("Test/SubmitTest")]
        public async Task<IActionResult> SubmitTest([FromBody] SubmitTestRequest request)
        {
            _logger.LogInformation("SubmitTest called for testId: {TestId}, userId: {UserId}",
                request.TestId, request.UserId);

            try
            {
                if (request.TestId == Guid.Empty)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Test ID không hợp lệ"
                    });
                }

                if (request.UserId == Guid.Empty)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User ID không hợp lệ. Vui lòng đăng nhập để làm bài test."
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

                var result = await _testService.SubmitTestAsync(request);

                _logger.LogInformation(
                    "Test submitted successfully. SessionId: {SessionId}, Score: {Score}, Type: {Type}",
                    result.SessionId,
                    result.TotalScore,
                    result.ResultTypeCode ?? "N/A"
                );

                return Json(new
                {
                    success = true,
                    message = "Nộp bài thành công!",
                    data = new
                    {
                        sessionId = result.SessionId,
                        testId = result.TestId,
                        testName = result.TestName,
                        score = result.TotalScore,
                        answeredQuestions = result.AnsweredQuestions,
                        totalQuestions = result.TotalQuestions,
                        completionRate = result.TotalQuestions > 0
                            ? Math.Round((decimal)result.AnsweredQuestions / result.TotalQuestions * 100, 0)
                            : 0,
                        timeSpent = result.TimeSpent,
                        resultTypeCode = result.ResultTypeCode,
                        categoryCode = result.CategoryCode,
                        resultSummary = result.ResultSummary,

                        personalityType = result.PersonalityType != null ? new
                        {
                            typeId = result.PersonalityType.TypeId,
                            typeCode = result.PersonalityType.TypeCode,
                            typeName = result.PersonalityType.TypeName,
                            typeNickname = result.PersonalityType.TypeNickname,
                            description = result.PersonalityType.Description,
                            strengths = result.PersonalityType.Strengths,
                            weaknesses = result.PersonalityType.Weaknesses,
                            careerPaths = result.PersonalityType.CareerPaths,
                            famousPersons = result.PersonalityType.FamousPersons,
                            colorCode = result.PersonalityType.ColorCode,
                            iconClass = result.PersonalityType.IconClass
                        } : null,

                        dimensionScores = result.DimensionScores,
                        completedAt = result.CompletedAt
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error submitting test");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting test");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra khi nộp bài. Vui lòng thử lại."
                });
            }
        }

        [HttpGet]
        [Route("Test/Result/{sessionId}")]
        public async Task<IActionResult> Result(Guid sessionId)
        {
            try
            {
                var session = await _testService.GetTestSessionAsync(sessionId);

                if (session == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy kết quả test";
                    return RedirectToAction("Tests");
                }

                return View(session);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading test result");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi tải kết quả";
                return RedirectToAction("Tests");
            }
        }

        [HttpGet]
        [Route("Test/GetUserHistory")]
        public async Task<IActionResult> GetUserHistory([FromQuery] Guid userId, [FromQuery] Guid? testId = null)
        {
            try
            {
                if (userId == Guid.Empty)
                {
                    return Json(new
                    {
                        success = false,
                        message = "User ID không hợp lệ",
                        data = new List<object>()
                    });
                }

                var history = await _testService.GetUserTestHistoryAsync(userId, testId);

                return Json(new
                {
                    success = true,
                    message = "Success",
                    totalSessions = history.Count,
                    data = history.Select(h => new
                    {
                        sessionId = h.SessionId,
                        testId = h.TestId,
                        testName = h.TestName,
                        startedAt = h.StartedAt,
                        completedAt = h.CompletedAt,
                        isCompleted = h.IsCompleted,
                        totalScore = h.TotalScore,
                        resultTypeCode = h.ResultTypeCode,
                        timeSpent = h.TimeSpent
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user test history");
                return Json(new
                {
                    success = false,
                    message = "Có lỗi xảy ra",
                    data = new List<object>()
                });
            }
        }

        [HttpGet]
        [Route("Test/GetVARKStyles")]
        public async Task<IActionResult> GetVARKStyles()
        {
            try
            {
                var varkStyles = await _varkStyleService.GetAllVARKStylesAsync();

                if (varkStyles == null || !varkStyles.Any())
                {
                    _logger.LogWarning("No VARK styles found in database");
                    return Json(new
                    {
                        success = false,
                        message = "No VARK styles found",
                        data = new List<object>()
                    });
                }

                var result = varkStyles.Select(v => new
                {
                    styleId = v.StyleId,
                    styleCode = v.StyleCode,
                    styleName = v.StyleName,
                    description = v.Description,
                    learningTips = v.LearningTips,
                    weaknesses = v.Weaknesses,
                    tools = v.Tools,
                    advice = v.Advice
                }).ToList();

                _logger.LogInformation("Loaded {Count} VARK styles successfully", result.Count);

                return Json(new
                {
                    success = true,
                    message = "Success",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all VARK styles");
                return Json(new
                {
                    success = false,
                    message = "Error loading VARK styles: " + ex.Message,
                    data = new List<object>()
                });
            }
        }

        #region Helper Methods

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
}