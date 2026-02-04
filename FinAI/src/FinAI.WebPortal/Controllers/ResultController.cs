using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    public class ResultController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly ITestService _testService;
        private readonly IAIService _aiService;
        public ResultController(FinAIDbContext context,ITestService testService, IAIService aiService)
        {
            _context = context;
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

                var aiReport = await _context.AnalysisReports.FirstOrDefaultAsync(a => a.TestSessionId == sessionId);

                // Kiểm tra subscription status
                bool hasActiveSubscription = false;
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid userId))
                {
                    hasActiveSubscription = await _context.UserSubscriptions
                        .AnyAsync(s => s.UserId == userId && 
                                      s.Status == "Active" && 
                                      s.ExpiresAt > DateTime.UtcNow);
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
                        personalityType = result.PersonalityType,
                        hasActiveSubscription = hasActiveSubscription,
                        isAuthenticated = User.Identity?.IsAuthenticated ?? false,
                        aiReport = aiReport != null ? new
                        {
                            reportId = aiReport.ReportId,
                            reportTitle = aiReport.ReportTitle,
                            executiveSummary = aiReport.ExecutiveSummary,
                            personalityAnalysis = aiReport.PersonalityAnalysis,
                            strengthWeaknessAnalysis = aiReport.StrengthWeaknessAnalysis,
                            developmentAdvice = aiReport.DevelopmentAdvice,
                            createdAt = aiReport.CreatedAt
                        } : null
                    }
                });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Lỗi server khi tải kết quả" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAIAnalysis([FromBody] GenerateAIRequest request)
        {
            // Kiểm tra user đã đăng nhập chưa
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để sử dụng tính năng này", requireLogin = true });
            }

            // Kiểm tra user có subscription active không
            var hasActiveSubscription = await _context.UserSubscriptions
                .AnyAsync(s => s.UserId == userId && 
                              s.Status == "Active" && 
                              s.ExpiresAt > DateTime.UtcNow);

            if (!hasActiveSubscription)
            {
                return Json(new { 
                    success = false, 
                    message = "Bạn cần đăng ký gói dịch vụ để sử dụng tính năng Phân tích AI", 
                    requireSubscription = true 
                });
            }

            var existingReport = await _context.AnalysisReports
                .FirstOrDefaultAsync(r => r.TestSessionId == request.SessionId);
            if (existingReport != null)
            {
                return Json(new { success = true, data = existingReport.ExecutiveSummary });
            }
            var testSession = await _testService.GetTestSessionAsync(request.SessionId);

            if (testSession == null) return NotFound("Không tìm thấy kết quả test.");
            var resultViewModel = new TestResultViewModel
            {
                TestName = testSession.TestName,
                ResultTypeCode = testSession.ResultTypeCode,
                CategoryCode = testSession.CategoryCode,
                DimensionScores = testSession.DimensionScores,
                ResultSummary = testSession.ResultSummary,
                UserName = "Bạn"
            };

            try
            {
                var analysis = await _aiService.GenerateAnalysisAsync(resultViewModel);
                var newReport = new AnalysisReport
                {
                    UserId = testSession.UserId,
                    TestSessionId = request.SessionId,
                    ReportTitle = $"Phân tích AI - {testSession.TestName}",
                    ExecutiveSummary = analysis,
                    CreatedAt = DateTime.UtcNow
                };
                _context.AnalysisReports.Add(newReport);
                await _context.SaveChangesAsync();
                return Json(new { success = true, data = analysis });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "AI đang bận, vui lòng thử lại sau." });
            }
        }
    }
}