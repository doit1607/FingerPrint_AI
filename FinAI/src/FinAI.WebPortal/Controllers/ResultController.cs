using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinAI.WebPortal.Controllers
{
    public class ResultController : Controller
    {
        private readonly ITestService _testService;
        private readonly IAIService _aiService;
        public ResultController(ITestService testService, IAIService aiService)
        {
            _testService = testService;
            _aiService = aiService;
        }

        [HttpGet]
        public IActionResult Index(Guid? sessionId)
        {
            if (!sessionId.HasValue || sessionId == Guid.Empty)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.SessionId = sessionId;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetResult([FromQuery] Guid sessionId)
        {
            try
            {
                if (sessionId == Guid.Empty)
                {
                    return Json(new { success = false, message = "Session ID không hợp lệ" });
                }

                var result = await _testService.GetTestSessionAsync(sessionId);

                if (result == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy kết quả" });
                }

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        sessionId = result.SessionId,
                        testId = result.TestId,
                        testName = result.TestName,
                        totalScore = result.TotalScore,
                        resultTypeCode = result.ResultTypeCode,
                        resultSummary = result.ResultSummary,
                        categoryCode = result.CategoryCode,

                        totalQuestions = result.TotalQuestions,
                        answeredQuestions = result.AnsweredQuestions,
                        timeSpent = result.TimeSpent,                 
                        completionRate = result.TotalQuestions > 0
                            ? Math.Round((double)result.AnsweredQuestions / result.TotalQuestions * 100, 0)
                            : 0,

                        dimensionScores = result.DimensionScores,
                        detailedResults = result.DetailedResults,
                        personalityType = result.PersonalityType
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi server khi tải kết quả" });
            }
        }

        // Controllers/ResultController.cs
        [HttpPost]
        public async Task<IActionResult> GetAIAnalysis([FromBody] GenerateAIRequest request)
        {
            var testSession = await _testService.GetTestSessionAsync(request.SessionId);

            if (testSession == null) return NotFound("Không tìm thấy kết quả test.");
            var resultViewModel = new TestResultViewModel
            {
                TestName = testSession.TestName,
                ResultTypeCode = testSession.ResultTypeCode,
                CategoryCode = testSession.CategoryCode,
                DimensionScores = testSession.DimensionScores,
                UserName = "Bạn"
            };

            try
            {
                var analysis = await _aiService.GenerateAnalysisAsync(resultViewModel);
                return Json(new { success = true, data = analysis });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "AI đang bận, vui lòng thử lại sau." });
            }
        }
    }
}