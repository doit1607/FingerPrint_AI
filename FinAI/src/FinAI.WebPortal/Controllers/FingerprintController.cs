using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using FinAI.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinAI.WebPortal.Controllers
{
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

        public IActionResult Index()
        {
            // Redirect to home with message - feature under development
            TempData["Info"] = "Tính năng phân tích vân tay đang được phát triển. Vui lòng quay lại sau!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UploadFingerprints([FromForm] List<IFormFile> files, [FromForm] List<string> fingerCodes, [FromForm] string submissionType = "manual")
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { message = "Vui lòng đăng nhập để sử dụng dịch vụ" });
                }

                if (files == null || files.Count == 0)
                {
                    return BadRequest(new { message = "Vui lòng chọn ít nhất một ảnh vân tay" });
                }

                if (files.Count > 10)
                {
                    return BadRequest(new { message = "Chỉ được upload tối đa 10 ảnh vân tay" });
                }

                if (fingerCodes == null || fingerCodes.Count != files.Count)
                {
                    return BadRequest(new { message = "Vui lòng chọn ngón tay cho mỗi ảnh" });
                }

                // Validate file types and sizes
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var maxFileSize = 5 * 1024 * 1024; // 5MB
                var invalidFiles = new List<string>();

                // TEMPORARY: Disable strict validation for testing
                bool enableStrictValidation = false;

                foreach (var file in files)
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        return BadRequest(new { message = $"File {file.FileName} không đúng định dạng. Chỉ chấp nhận JPG, JPEG, PNG" });
                    }

                    if (file.Length > maxFileSize)
                    {
                        return BadRequest(new { message = $"File {file.FileName} vượt quá kích thước cho phép (5MB)" });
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
                        message = "Một số ảnh không hợp lệ",
                        errors = invalidFiles
                    });
                }

                // Check for duplicate finger codes
                var duplicates = fingerCodes.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
                if (duplicates.Any())
                {
                    return BadRequest(new { message = "Không thể upload nhiều ảnh cho cùng một ngón tay" });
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

                // TODO: Trigger AI analysis here
                // await AnalyzeFingerprintsAsync(submission.SubmissionId);

                return Ok(new
                {
                    message = "Upload thành công! Hệ thống đang phân tích vân tay của bạn.",
                    submissionId = submission.SubmissionId,
                    status = "processing"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading fingerprints");
                return StatusCode(500, new { message = "Có lỗi xảy ra khi upload ảnh vân tay", error = ex.Message });
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSubmissions()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { message = "Vui lòng đăng nhập" });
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

                return Ok(submissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting submissions");
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSubmissionDetail(Guid submissionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { message = "Vui lòng đăng nhập" });
                }

                var submission = await _context.FingerprintSubmissions
                    .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                    .Include(s => s.FingerprintImages)
                    .Include(s => s.AnalysisReports)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { message = "Không tìm thấy dữ liệu" });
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

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting submission detail");
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AnalyzeFingerprints(Guid submissionId)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                {
                    return Unauthorized(new { message = "Vui lòng đăng nhập" });
                }

                var submission = await _context.FingerprintSubmissions
                    .Where(s => s.SubmissionId == submissionId && s.UserId == userId)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { message = "Không tìm thấy dữ liệu" });
                }

                // Use service to analyze fingerprints
                var success = await _fingerprintService.AnalyzeFingerprintsAsync(submissionId);

                if (success)
                {
                    return Ok(new
                    {
                        message = "Phân tích hoàn tất!",
                        submissionId = submission.SubmissionId,
                        status = "completed"
                    });
                }
                else
                {
                    return StatusCode(500, new { message = "Có lỗi xảy ra khi phân tích" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing fingerprints");
                return StatusCode(500, new { message = "Có lỗi xảy ra khi phân tích", error = ex.Message });
            }
        }

        private string GetRandomPatternType()
        {
            var patterns = new[] { "Loop", "Whorl", "Arch", "Composite" };
            return patterns[new Random().Next(patterns.Length)];
        }
    }
}
