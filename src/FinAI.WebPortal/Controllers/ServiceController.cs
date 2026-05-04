using Microsoft.AspNetCore.Mvc;
using FinAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FinAI.WebPortal.Controllers
{
    public class ServiceController : Controller
    {
        private readonly FinAIDbContext _context;

        public ServiceController(FinAIDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            try
            {
                Guid? userId = null;
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid uid))
                {
                    userId = uid;
                }

                var services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync();

                var result = new List<object>();

                foreach (var s in services)
                {
                    bool hasActiveSubscription = false;
                    DateTime? currentEndDate = null;
                    int? daysRemaining = null;

                    if (userId.HasValue)
                    {
                        var activeSubscription = await _context.UserSubscriptions
                            .Where(sub => sub.UserId == userId.Value &&
                                         sub.ServiceId == s.ServiceId &&
                                         sub.Status == "Active" &&
                                         sub.ExpiresAt > DateTime.UtcNow)
                            .OrderByDescending(sub => sub.ExpiresAt)
                            .FirstOrDefaultAsync();

                        if (activeSubscription != null)
                        {
                            hasActiveSubscription = true;
                            currentEndDate = activeSubscription.ExpiresAt;
                            daysRemaining = activeSubscription.ExpiresAt.HasValue 
                                ? (int)(activeSubscription.ExpiresAt.Value - DateTime.UtcNow).TotalDays 
                                : 0;
                        }
                    }

                    result.Add(new
                    {
                        s.ServiceId,
                        s.ServiceName,
                        s.ServiceSlug,
                        s.Description,
                        s.Price,
                        s.OriginalPrice,
                        s.Currency,
                        Features = ParseFeatures(s.Features),
                        s.IsPopular,
                        s.IsActive,
                        s.DisplayOrder,
                        s.DurationDay,
                        hasActiveSubscription,
                        currentEndDate,
                        daysRemaining
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi tải dữ liệu dịch vụ",
                    error = ex.Message
                });
            }
        }

        private List<string> ParseFeatures(string? featuresJson)
        {
            if (string.IsNullOrWhiteSpace(featuresJson))
            {
                return new List<string>();
            }

            try
            {
                if (featuresJson.TrimStart().StartsWith("["))
                {
                    var features = JsonSerializer.Deserialize<List<string>>(featuresJson);
                    return features ?? new List<string>();
                }
                
                var separators = new[] { ';', ',' };
                return featuresJson
                    .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .Where(f => !string.IsNullOrWhiteSpace(f))
                    .ToList();
            }
            catch (Exception)
            {
                return new List<string> { featuresJson };
            }
        }
    }
}