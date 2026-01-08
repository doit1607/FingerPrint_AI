using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Services
{
    public class ServiceManagementService : IServiceManagementService
    {
        private readonly FinAIDbContext _context;

        public ServiceManagementService(FinAIDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceManagementViewModel> GetServicesAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter)
        {
            var query = _context.Services.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.ServiceName.Contains(searchTerm) ||
                                        (s.Description != null && s.Description.Contains(searchTerm)));
            }

            if (statusFilter == "Active")
            {
                query = query.Where(s => s.IsActive);
            }
            else if (statusFilter == "Inactive")
            {
                query = query.Where(s => !s.IsActive);
            }

            var totalServices = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalServices / (double)pageSize);

            // ✅ FIX: Lấy data trước, sau đó mới parse Features
            var servicesData = await query
                .OrderBy(s => s.DisplayOrder)
                .ThenByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // ✅ Parse Features sau khi đã lấy data từ database
            var services = servicesData.Select(s => new ServiceDto
            {
                Id = s.ServiceId,
                Name = s.ServiceName,
                Description = s.Description ?? "",
                Category = "Service",
                Price = s.Price,
                PricingModel = s.Currency ?? "VNĐ",
                Status = s.IsActive ? "Active" : "Inactive",
                IconClass = s.IconClass ?? "bi-star",
                Features = ParseFeatures(s.Features), // ✅ Bây giờ gọi được vì không còn trong query
                TotalSubscribers = 0,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            }).ToList();

            return new ServiceManagementViewModel
            {
                Services = services,
                TotalServices = totalServices,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                CategoryFilter = categoryFilter,
                StatusFilter = statusFilter
            };
        }

        public async Task<ServiceDto?> GetServiceByIdAsync(int id)
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.ServiceId == id);

            if (service == null) return null;

            return new ServiceDto
            {
                Id = service.ServiceId,
                Name = service.ServiceName,
                Description = service.Description ?? "",
                Category = "Service",
                Price = service.Price,
                PricingModel = service.Currency ?? "VNĐ",
                Status = service.IsActive ? "Active" : "Inactive",
                IconClass = service.IconClass ?? "bi-star",
                Features = ParseFeatures(service.Features),
                TotalSubscribers = 0,
                CreatedAt = service.CreatedAt,
                UpdatedAt = service.UpdatedAt
            };
        }

        public async Task<bool> CreateServiceAsync(CreateServiceViewModel model)
        {
            try
            {
                var service = new FinAI.Infrastructure.Models.Service
                {
                    ServiceName = model.Name,
                    ServiceSlug = GenerateSlug(model.Name),
                    Description = model.Description,
                    IconClass = model.IconClass,
                    Price = model.Price,
                    Currency = model.PricingModel,
                    Features = ConvertFeaturesToJson(model.Features),
                    IsPopular = false,
                    IsActive = model.Status == "Active",
                    DisplayOrder = 0,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateServiceAsync(EditServiceViewModel model)
        {
            try
            {
                var service = await _context.Services.FindAsync(model.Id);
                if (service == null) return false;

                service.ServiceName = model.Name;
                service.ServiceSlug = GenerateSlug(model.Name);
                service.Description = model.Description;
                service.IconClass = model.IconClass;
                service.Price = model.Price;
                service.Currency = model.PricingModel;
                service.Features = ConvertFeaturesToJson(model.Features);
                service.IsActive = model.Status == "Active";
                service.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null) return false;

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ToggleServiceStatusAsync(int id)
        {
            try
            {
                var service = await _context.Services.FindAsync(id);
                if (service == null) return false;

                service.IsActive = !service.IsActive;
                service.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ✅ Helper methods - Có thể để private hoặc static đều được
        private static List<string> ParseFeatures(string? featuresJson)
        {
            if (string.IsNullOrWhiteSpace(featuresJson))
                return new List<string>();

            try
            {
                if (featuresJson.TrimStart().StartsWith("["))
                {
                    var features = JsonSerializer.Deserialize<List<string>>(featuresJson);
                    return features ?? new List<string>();
                }

                return featuresJson.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .Where(f => !string.IsNullOrWhiteSpace(f))
                    .ToList();
            }
            catch
            {
                return new List<string> { featuresJson };
            }
        }

        private static string ConvertFeaturesToJson(List<string> features)
        {
            if (features == null || !features.Any())
                return "[]";

            return JsonSerializer.Serialize(features);
        }

        private static string GenerateSlug(string text)
        {
            text = text.ToLower().Trim();
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\-]", "");
            return text;
        }
    }
}