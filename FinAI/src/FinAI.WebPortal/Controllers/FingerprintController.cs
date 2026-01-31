using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinAI.WebPortal.Controllers
{
    public class FingerprintController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FingerprintController> _logger;

        public FingerprintController(
            FinAIDbContext context,
            IWebHostEnvironment environment,
            ILogger<FingerprintController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UploadFingerprints([FromForm] List<IFormFile> files, [FromForm] string submissionType = "manual")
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

                // Validate file types and sizes
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var maxFileSize = 5 * 1024 * 1024; // 5MB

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

                var fingerCodes = new[] { "thumb_left", "index_left", "middle_left", "ring_left", "pinky_left",
                                         "thumb_right", "index_right", "middle_right", "ring_right", "pinky_right" };

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var fingerCode = i < fingerCodes.Length ? fingerCodes[i] : $"finger_{i + 1}";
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
                    .Include(s => s.FingerprintImages)
                    .FirstOrDefaultAsync();

                if (submission == null)
                {
                    return NotFound(new { message = "Không tìm thấy dữ liệu" });
                }

                // TODO: Implement AI analysis logic here
                // For now, just simulate analysis
                submission.Status = "completed";
                submission.UpdatedAt = DateTime.UtcNow;

                // Update fingerprint images with mock analysis results
                foreach (var image in submission.FingerprintImages)
                {
                    image.PatternType = GetRandomPatternType();
                    image.ConfidenceScore = (decimal)(new Random().NextDouble() * 0.3 + 0.7); // 0.7-1.0
                    image.QualityScore = new Random().Next(70, 100);
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Phân tích hoàn tất!",
                    submissionId = submission.SubmissionId,
                    status = submission.Status
                });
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
