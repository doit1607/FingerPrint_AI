using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.Services;
using FinAI.ViewModels;
using FinAI.WebPortal.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinAI.WebPortal.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("Admin")]
    public class ServiceManagementController : Controller
    {
        private readonly FinAIDbContext _context;
        private readonly IServiceManagementService _serviceManagementService;
        public ServiceManagementController(FinAIDbContext context,IServiceManagementService serviceManagementService)
        {
            _context = context;
            _serviceManagementService = serviceManagementService;
        }
        [Route("Services")]
        public async Task<IActionResult> Services(int page = 1, string searchTerm = "",
            string categoryFilter = "All", string statusFilter = "All")
        {
            var model = await _serviceManagementService.GetServicesAsync(
                page, 10, searchTerm, categoryFilter, statusFilter);

            return View(model);
        }

        [HttpGet]
        [Route("GetAllServices")]
        public async Task<IActionResult> GetAllServices()
        {
            try
            {
                var services = await _context.Services
                    .Include(s => s.UserSubscriptions)
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync();

                var result = services.Select(s => new
                {
                    ServiceId = s.ServiceId,
                    ServiceName = s.ServiceName,
                    ServiceSlug = s.ServiceSlug,
                    Description = s.Description,
                    Price = s.Price,
                    OriginalPrice = s.OriginalPrice,
                    Currency = s.Currency,
                    ServiceType = s.ServiceType,
                    DurationDay = s.DurationDay,
                    Features = Helper.ParseFeaturesFromJson(s.Features),
                    IsPopular = s.IsPopular,
                    IsActive = s.IsActive,
                    DisplayOrder = s.DisplayOrder,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    FormattedPrice = Helper.FormatPrice(s.Price, s.Currency),
                    TotalSubscribers = s.UserSubscriptions.Count(us => us.Status == "Active")
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải dữ liệu dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetServiceDetail/{id}")]

        public async Task<IActionResult> GetServiceDetail(Guid id)
        {
            try
            {
                var service = await _context.Services
                    .Include(s => s.UserSubscriptions)
                    .FirstOrDefaultAsync(s => s.ServiceId == id);

                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                var result = new
                {
                    ServiceId = service.ServiceId,
                    ServiceName = service.ServiceName,
                    ServiceSlug = service.ServiceSlug,
                    Description = service.Description,
                    Price = service.Price,
                    OriginalPrice = service.OriginalPrice,
                    Currency = service.Currency,
                    ServiceType = service.ServiceType,
                    DurationDay = service.DurationDay,
                    Features = Helper.ParseFeaturesFromJson(service.Features),
                    FeaturesRaw = service.Features ?? "[]",
                    IsPopular = service.IsPopular,
                    IsActive = service.IsActive,
                    DisplayOrder = service.DisplayOrder,
                    CreatedAt = service.CreatedAt,
                    UpdatedAt = service.UpdatedAt,
                    TotalSubscribers = service.UserSubscriptions.Count(us => us.Status == "Active")
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tải chi tiết dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("CreateNewService")]
        public async Task<IActionResult> CreateNewService([FromBody] CreateServiceDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }

                var slug = Helper.GenerateSlug(model.ServiceName);

                var service = new Service
                {
                    ServiceName = model.ServiceName,
                    ServiceSlug = slug,
                    Description = model.Description,
                    Price = model.Price,
                    OriginalPrice = model.OriginalPrice,
                    Currency = model.Currency ?? "VND",
                    ServiceType = model.ServiceType,
                    DurationDay = model.DurationDay,
                    Features = Helper.ConvertFeaturesToJson(model.Features),
                    IsPopular = model.IsPopular,
                    IsActive = true,
                    DisplayOrder = model.DisplayOrder,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Tạo dịch vụ thành công!",
                    serviceId = service.ServiceId
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi tạo dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("UpdateExistingService/{id}")]
        public async Task<IActionResult> UpdateExistingService(Guid id, [FromBody] UpdateServiceDto model)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.ServiceName = model.ServiceName;
                service.ServiceSlug = Helper.GenerateSlug(model.ServiceName);
                service.Description = model.Description;
                service.Price = model.Price;
                service.OriginalPrice = model.OriginalPrice;
                service.Currency = model.Currency ?? service.Currency;
                service.ServiceType = model.ServiceType;
                service.DurationDay = model.DurationDay;
                service.IsActive = model.IsActive;
                service.Features = Helper.ConvertFeaturesToJson(model.Features);
                service.IsPopular = model.IsPopular;
                service.DisplayOrder = model.DisplayOrder;
                service.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật dịch vụ thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi cập nhật dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("DeleteExistingService/{id}")]
        public async Task<IActionResult> DeleteExistingService(Guid id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Xóa dịch vụ thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi xóa dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPost]
        [Route("ToggleServiceActiveStatus/{id}")]
        public async Task<IActionResult> ToggleServiceActiveStatus(Guid id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy dịch vụ" });
                }

                service.IsActive = !service.IsActive;
                service.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = $"Dịch vụ đã được {(service.IsActive ? "kích hoạt" : "vô hiệu hóa")}!",
                    isActive = service.IsActive
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi thay đổi trạng thái",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("GetDashboardStats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var totalServices = await _context.Services.CountAsync();
                var activeServices = await _context.Services.CountAsync(s => s.IsActive);
                var totalUsers = await _context.Users.CountAsync();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        totalServices,
                        activeServices,
                        totalUsers,
                        timestamp = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
