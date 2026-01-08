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
                var services = await _context.Services
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync();

                // Transform data and parse Features
                var result = services.Select(s => new
                {
                    s.ServiceId,
                    s.ServiceName,
                    s.ServiceSlug,
                    s.Description,
                    s.IconClass,
                    s.Price,
                    s.Currency,
                    Features = ParseFeatures(s.Features),
                    s.IsPopular,
                    s.IsActive,
                    s.DisplayOrder
                }).ToList();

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

        // Helper method to parse Features - hỗ trợ cả JSON array và dấu phẩy/chấm phẩy
        private List<string> ParseFeatures(string? featuresJson)
        {
            if (string.IsNullOrWhiteSpace(featuresJson))
            {
                return new List<string>();
            }

            try
            {
                // Try to parse as JSON array first
                if (featuresJson.TrimStart().StartsWith("["))
                {
                    var features = JsonSerializer.Deserialize<List<string>>(featuresJson);
                    return features ?? new List<string>();
                }
                
                // If not JSON, split by semicolon or comma
                var separators = new[] { ';', ',' };
                return featuresJson
                    .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .Where(f => !string.IsNullOrWhiteSpace(f))
                    .ToList();
            }
            catch (Exception ex)
            {
                // If all parsing fails, return as single item
                return new List<string> { featuresJson };
            }
        }

        // Route: /Service/Details/{id} - Trang chi tiết dịch vụ
        public async Task<IActionResult> Details(int id)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceId == id && s.IsActive);

            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }
    }
}