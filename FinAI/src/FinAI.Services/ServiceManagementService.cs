using FinAI.Infrastructure.Data;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FinAI.Services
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

            var services = await query
                .OrderBy(s => s.DisplayOrder)
                .ThenByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new ServiceDto
                {
                    Id = s.ServiceId,
                    Name = s.ServiceName,
                    Description = s.Description ?? "",
                    Category = "Service", // Default category
                    Price = s.Price,
                    PricingModel = s.Currency ?? "VNĐ",
                    Status = s.IsActive ? "Active" : "Inactive",
                    IconClass = s.IconClass ?? "bi-star",
                    Features = ParseFeatures(s.Features),
                    TotalSubscribers = 0, // TODO: Implement subscription tracking
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    FormattedPrice = FormatPrice(s.Price, s.Currency ?? "VNĐ")
                })
                .ToListAsync();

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
                UpdatedAt = service.UpdatedAt,
                FormattedPrice = FormatPrice(service.Price, service.Currency ?? "VNĐ")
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

        // Helper methods - CHANGED TO STATIC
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

        private static string FormatPrice(decimal price, string currency)
        {
            if (currency.ToUpper() == "VNĐ" || currency.ToUpper() == "VND")
            {
                // Format Vietnamese currency: 2.500.000 VNĐ
                return $"{price:N0}".Replace(",", ".") + " VNĐ";
            }
            else if (currency.ToUpper() == "USD" || currency == "$")
            {
                // Format USD: $2,500.00
                return $"${price:N2}";
            }
            else
            {
                // Default format with currency code
                return $"{price:N2} {currency}";
            }
        }
    }
}