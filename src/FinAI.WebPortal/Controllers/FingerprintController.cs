using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinAI.WebPortal.Controllers
{
    [Authorize]
    public class FingerprintController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FingerprintController> _logger;
        private readonly IFingerprintService _fingerprintService;

        public FingerprintController(
            FinAIDbContext context,
            IWebHostEnvironment environment,
            ILogger<FingerprintController> logger,
            IFingerprintService fingerprintService)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
            _fingerprintService = fingerprintService;
        }

        /// <summary>
        /// Kiểm tra xem user có subscription hợp lệ không
        /// </summary>
        private async Task<bool> HasActiveFingerprintSubscriptionAsync(Guid userId)
        {
            return await _context.UserSubscriptions
                .AnyAsync(s => s.UserId == userId
                               && s.Status == "Active"
                               && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow)
                               && s.Service.ServiceType == "Fingerprint"); // Giả sử có ServiceType để phân biệt loại dịch vụ
        }

        /// <summary>
        /// Lấy thông tin subscription của user (nếu có)
        /// </summary>
        private async Task<UserSubscription?> GetActiveFingerprintSubscriptionAsync(Guid userId)
        {
            return await _context.UserSubscriptions
                .Include(s => s.Service)
                .FirstOrDefaultAsync(s => s.UserId == userId
                                          && s.Status == "Active"
                                          && (s.ExpiresAt == null || s.ExpiresAt > DateTime.UtcNow));
        }

        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                return RedirectToAction("Login", "Authentication");
            }

            // Kiểm tra subscription
            var hasSubscription = await HasActiveFingerprintSubscriptionAsync(userId);
            var subscription = await GetActiveFingerprintSubscriptionAsync(userId);

            ViewBag.HasSubscription = hasSubscription;
            ViewBag.Subscription = subscription;

            if (!hasSubscription)
            {
                TempData["Warning"] = "Bạn cần mua gói dịch vụ để sử dụng tính năng phân tích vân tay.";
            }

            return View();
        }

        public async Task<IActionResult> Report(Guid submissionId)
        {
            _logger.LogInformation($"🔍 Report called with submissionId: {submissionId}");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
            {
                _logger.LogWarning("⚠️ User not authenticated");
                return RedirectToAction("Login", "Authentication");
            }

            // ✅ Kiểm tra subscription
            var hasSubscription = await HasActiveFingerprintSubscriptionAsync(userId);
            if (!hasSubscription)
            {
                TempData["Error"] = "Bạn cần mua gói dịch vụ để xem báo cáo phân tích vân tay.";
                return RedirectToAction("Index", "Service");
            }

            var submission = await _context.FingerprintSubmissions
                .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                .Include(s => s.FingerprintImages)
                .Include(s => s.AnalysisReports)
                .FirstOrDefaultAsync();

            if (submission == null)
            {
                _logger.LogWarning($"❌ Submission not found: {submissionId} for user {userId}");
                TempData["Error"] = "Không tìm thấy dữ liệu báo cáo.";
                return RedirectToAction("Index");
            }

            _logger.LogInformation($"✅ Found submission with {submission.FingerprintImages.Count} images and {submission.AnalysisReports.Count} reports");
            return View(submission);
        }

        [HttpPost]
        public async Task<IActionResult> UploadFingerprints([FromForm] List<IFormFile> files, [FromForm] List<string> fingerCodes, [FromForm] string submissionType = "manual")
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, message = "Vui lòng đăng nhập để sử dụng dịch vụ" });
                }

                // ✅ Kiểm tra subscription trước khi upload
                var hasSubscription = await HasActiveFingerprintSubscriptionAsync(userId);
                if (!hasSubscription)
                {
                    return Unauthorized(new 
                    { 
                        success = false, 
                        message = "Bạn cần mua gói dịch vụ để sử dụng tính năng phân tích vân tay.",
                        requireSubscription = true,
                        redirectUrl = "/Service"
                    });
                }

                if (files == null || files.Count == 0)
                {
                    return BadRequest(new { success = false, message = "Vui lòng chọn ít nhất một ảnh vân tay" });
                }

                if (files.Count > 10)
                {
                    return BadRequest(new { success = false, message = "Chỉ được upload tối đa 10 ảnh vân tay" });
                }

                if (fingerCodes == null || fingerCodes.Count != files.Count)
                {
                    return BadRequest(new { success = false, message = "Vui lòng chọn ngón tay cho mỗi ảnh" });
                }

                // Validate file types and sizes
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var maxFileSize = 5 * 1024 * 1024; // 5MB
                var invalidFiles = new List<string>();

                // Set strict validation so bad images are blocked by Gemini
                bool enableStrictValidation = true;

                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(new { success = false, message = $"File {file.FileName} không đúng định dạng. Chỉ chấp nhận JPG, JPEG, PNG" });
                    }

                    if (file.Length > maxFileSize)
                    {
                        return BadRequest(new { success = false, message = $"File {file.FileName} vượt quá kích thước cho phép (5MB)" });
                    }

                    // Validate if file is actually a fingerprint image
                    if (enableStrictValidation)
                    {
                        try
                        {
                            using (var stream = file.OpenReadStream())
                            {
                                var (isFingerprint, message, confidence) = await _fingerprintService.ValidateFingerprintImageAsync(stream);

                                if (!isFingerprint)
                                {
                                    invalidFiles.Add($"{file.FileName}: {message}");
                                }

                                _logger.LogInformation($"Fingerprint validation for {file.FileName}: {isFingerprint}, confidence: {confidence:P0}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, $"Error validating {file.FileName}");
                            invalidFiles.Add($"{file.FileName}: Không thể xác thực ảnh");
                        }
                    }
                }

                // If any files failed validation, return error
                if (invalidFiles.Any())
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Một số ảnh không hợp lệ",
                        errors = invalidFiles
                    });
                }

                // Check for duplicate finger codes
                var duplicates = fingerCodes.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
                if (duplicates.Any())
                {
                    return BadRequest(new { success = false, message = "Không thể upload nhiều ảnh cho cùng một ngón tay" });
                }

                // Create submission
                var submission = new FingerprintSubmission
                {
                    SubmissionId = Guid.NewGuid(),
                    UserId = userId,
                    Status = "processing",
                    SubmissionType = submissionType,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.FingerprintSubmissions.Add(submission);

                // Save files and create fingerprint images
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "fingerprints", submission.SubmissionId.ToString());
                Directory.CreateDirectory(uploadPath);

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var fingerCode = fingerCodes[i];
                    var fileName = $"{fingerCode}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var fingerprintImage = new FingerprintImage
                    {
                        ImageId = Guid.NewGuid(),
                        SubmissionId = submission.SubmissionId,
                        FingerCode = fingerCode,
                        ImageUrl = $"/uploads/fingerprints/{submission.SubmissionId}/{fileName}",
                        QualityScore = 0 // Will be updated by AI analysis
                    };

                    _context.FingerprintImages.Add(fingerprintImage);
                }

                await _context.SaveChangesAsync();

                // Trigger AI analysis in background
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _fingerprintService.AnalyzeFingerprintsAsync(submission.SubmissionId, _environment.WebRootPath);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error analyzing fingerprints for submission {submission.SubmissionId}");
                    }
                });

                return Ok(new
                {
                    success = true,
                    message = "Upload thành công! Hệ thống đang phân tích vân tay của bạn.",
                    submissionId = submission.SubmissionId,
                    status = "processing"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading fingerprints");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra khi upload ảnh vân tay", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubmissions()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, message = "Vui lòng đăng nhập" });
                }

                var submissions = await _context.FingerprintSubmissions
                    .Where(s => s.UserId == userId)
                    .Include(s => s.FingerprintImages)
                    .OrderByDescending(s => s.CreatedAt)
                    .Select(s => new FingerprintSubmissionViewModel
                    {
                        SubmissionId = s.SubmissionId,
                        UserId = s.UserId,
                        Status = s.Status,
                        SubmissionType = s.SubmissionType,
                        CreatedAt = s.CreatedAt,
                        Images = s.FingerprintImages.Select(img => new FingerprintImageViewModel
                        {
                            ImageId = img.ImageId,
                            FingerCode = img.FingerCode,
                            ImageUrl = img.ImageUrl,
                            PatternType = img.PatternType,
                            ConfidenceScore = img.ConfidenceScore,
                            QualityScore = img.QualityScore
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = submissions });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting submissions");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetSubmissionDetail(Guid submissionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, message = "Vui lòng đăng nhập" });
                }

                var submission = await _context.FingerprintSubmissions
                    .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                    .Include(s => s.FingerprintImages)
                    .Include(s => s.AnalysisReports)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { success = false, message = "Không tìm thấy dữ liệu" });
                }

                var result = new
                {
                    submissionId = submission.SubmissionId,
                    status = submission.Status,
                    submissionType = submission.SubmissionType,
                    createdAt = submission.CreatedAt,
                    updatedAt = submission.UpdatedAt,
                    images = submission.FingerprintImages.Select(img => new
                    {
                        imageId = img.ImageId,
                        fingerCode = img.FingerCode,
                        imageUrl = img.ImageUrl,
                        patternType = img.PatternType,
                        confidenceScore = img.ConfidenceScore,
                        qualityScore = img.QualityScore
                    }).ToList(),
                    reports = submission.AnalysisReports.Select(r => new
                    {
                        reportId = r.ReportId,
                        reportTitle = r.ReportTitle,
                        createdAt = r.CreatedAt
                    }).ToList()
                };

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting submission detail");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AnalyzeFingerprints(Guid submissionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, message = "Vui lòng đăng nhập" });
                }

                // ✅ Kiểm tra subscription
                var hasSubscription = await HasActiveFingerprintSubscriptionAsync(userId);
                if (!hasSubscription)
                {
                    return Unauthorized(new 
                    { 
                        success = false, 
                        message = "Bạn cần mua gói dịch vụ để sử dụng tính năng này." 
                    });
                }

                var submission = await _context.FingerprintSubmissions
                    .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { success = false, message = "Không tìm thấy dữ liệu" });
                }

                // Use service to analyze fingerprints
                var success = await _fingerprintService.AnalyzeFingerprintsAsync(submissionId, _environment.WebRootPath);

                if (success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Phân tích hoàn tất!",
                        submissionId = submission.SubmissionId,
                        status = "completed"
                    });
                }
                else
                {
                    return StatusCode(500, new { success = false, message = "Có lỗi xảy ra khi phân tích" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing fingerprints");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra khi phân tích", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GenerateAIReport(Guid submissionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, message = "Vui lòng đăng nhập" });
                }

                // ✅ Kiểm tra subscription
                var hasSubscription = await HasActiveFingerprintSubscriptionAsync(userId);
                if (!hasSubscription)
                {
                    return Unauthorized(new 
                    { 
                        success = false, 
                        message = "Bạn cần mua gói dịch vụ để tạo báo cáo AI." 
                    });
                }

                var submission = await _context.FingerprintSubmissions
                    .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                    .Include(s => s.FingerprintImages)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { success = false, message = "Không tìm thấy dữ liệu" });
                }

                // Check if report already exists
                var existingReport = await _context.AnalysisReports
                    .FirstOrDefaultAsync(r => r.FingerprintSubmissionId == submissionId);

                if (existingReport != null)
                {
                    return Ok(new { success = true, message = "Báo cáo đã tồn tại" });
                }

                // Generate AI analysis using FingerprintService
                var aiAnalysis = await _fingerprintService.GenerateFingerprintAnalysisAsync(submission);

                if (string.IsNullOrEmpty(aiAnalysis))
                {
                    return StatusCode(500, new { success = false, message = "Không thể tạo phân tích AI" });
                }

                // Create new AnalysisReport
                var report = new AnalysisReport
                {
                    ReportId = Guid.NewGuid(),
                    UserId = userId,
                    FingerprintSubmissionId = submissionId,
                    ReportTitle = "Phân Tích Vân Tay - AI Report",
                    ExecutiveSummary = aiAnalysis,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AnalysisReports.Add(report);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Tạo báo cáo thành công!" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating AI report");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        /// <summary>
        /// API kiểm tra trạng thái subscription của user
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CheckSubscription()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { success = false, hasSubscription = false });
                }

                var subscription = await GetActiveFingerprintSubscriptionAsync(userId);
                var hasSubscription = subscription != null;

                if (hasSubscription && subscription != null)
                {
                    return Ok(new
                    {
                        success = true,
                        hasSubscription = true,
                        subscription = new
                        {
                            serviceName = subscription.Service.ServiceName,
                            expiresAt = subscription.ExpiresAt,
                            status = subscription.Status
                        }
                    });
                }

                return Ok(new { success = true, hasSubscription = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking subscription");
                return StatusCode(500, new { success = false, message = "Có lỗi xảy ra" });
            }
        }
    }
}
