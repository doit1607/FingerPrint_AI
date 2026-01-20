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

        /// <summary>
        /// ✅ SỬA: Map đúng với Model Service và ServiceDto
        /// </summary>
        public async Task<ServiceManagementViewModel> GetServicesAsync(
            int page, 
            int pageSize, 
            string searchTerm, 
            string categoryFilter, 
            string statusFilter)
        {
            var query = _context.Services
                .Include(s => s.UserSubscriptions) // ✅ Load subscriptions để tính TotalSubscribers
                .AsQueryable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => 
                    s.ServiceName.Contains(searchTerm) ||
                    (s.Description != null && s.Description.Contains(searchTerm)));
            }

            // ❌ BỎ: categoryFilter (Model Service không có Category)
            // Có thể filter theo ServiceType nếu cần
            // if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "All")
            // {
            //     query = query.Where(s => s.ServiceType == categoryFilter);
            // }

            // Status filter - Dùng IsActive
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
                    ServiceName = s.ServiceName, // ✅ Đúng với Model
                    Description = s.Description ?? "",
                    Price = s.Price,
                    Currency = s.Currency, // ✅ Đúng với Model
                    ServiceType = s.ServiceType, // ✅ THÊM
                    DurationDay = s.DurationDay, // ✅ THÊM
                    IsActive = s.IsActive, // ✅ Đúng với Model (bool)
                    IsPopular = s.IsPopular, // ✅ THÊM
                    DisplayOrder = s.DisplayOrder, // ✅ THÊM
                    Features = ParseFeatures(s.Features),
                    TotalSubscribers = s.UserSubscriptions.Count(us => us.Status == "Active"), // ✅ Tính từ UserSubscriptions
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt,
                    FormattedPrice = FormatPrice(s.Price, s.Currency)
                    // ❌ BỎ: Name, Status (string), IconClass, Category, PricingModel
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

        /// <summary>
        /// ✅ SỬA: Map đúng với ServiceDto
        /// </summary>
        public async Task<ServiceDto?> GetServiceByIdAsync(int id)
        {
            var service = await _context.Services
                .Include(s => s.UserSubscriptions)
                .FirstOrDefaultAsync(s => s.ServiceId == id);

            if (service == null) return null;

            return new ServiceDto
            {
                Id = service.ServiceId,
                ServiceName = service.ServiceName, // ✅ Đúng
                Description = service.Description ?? "",
                Price = service.Price,
                Currency = service.Currency, // ✅ Đúng
                ServiceType = service.ServiceType, // ✅ THÊM
                DurationDay = service.DurationDay, // ✅ THÊM
                IsActive = service.IsActive, // ✅ Đúng
                IsPopular = service.IsPopular, // ✅ THÊM
                DisplayOrder = service.DisplayOrder, // ✅ THÊM
                Features = ParseFeatures(service.Features),
                TotalSubscribers = service.UserSubscriptions.Count(us => us.Status == "Active"),
                CreatedAt = service.CreatedAt,
                UpdatedAt = service.UpdatedAt,
                FormattedPrice = FormatPrice(service.Price, service.Currency)
                // ❌ BỎ: Name, Status, IconClass, Category, PricingModel
            };
        }

        /// <summary>
        /// ✅ SỬA: Map đúng với Model Service
        /// </summary>
        public async Task<bool> CreateServiceAsync(CreateServiceViewModel model)
        {
            try
            {
                var service = new FinAI.Infrastructure.Models.Service
                {
                    ServiceName = model.ServiceName, // ✅ Sửa từ Name
                    ServiceSlug = GenerateSlug(model.ServiceName),
                    Description = model.Description,
                    Price = model.Price,
                    Currency = model.Currency ?? "VND", // ✅ Sửa từ PricingModel
                    ServiceType = model.ServiceType, // ✅ THÊM
                    DurationDay = model.DurationDay, // ✅ THÊM
                    Features = ConvertFeaturesToJson(model.Features),
                    IsPopular = model.IsPopular, // ✅ THÊM
                    IsActive = model.IsActive, // ✅ Sửa từ Status == "Active"
                    DisplayOrder = model.DisplayOrder, // ✅ THÊM
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                    // ❌ BỎ: IconClass
                };

                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Log exception nếu có
                Console.WriteLine($"Error creating service: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// ✅ SỬA: Map đúng với Model Service
        /// </summary>
        public async Task<bool> UpdateServiceAsync(EditServiceViewModel model)
        {
            try
            {
                var service = await _context.Services.FindAsync(model.Id);
                if (service == null) return false;

                service.ServiceName = model.ServiceName; // ✅ Sửa từ Name
                service.ServiceSlug = GenerateSlug(model.ServiceName);
                service.Description = model.Description;
                service.Price = model.Price;
                service.Currency = model.Currency ?? service.Currency; // ✅ Sửa từ PricingModel
                service.ServiceType = model.ServiceType; // ✅ THÊM
                service.DurationDay = model.DurationDay; // ✅ THÊM
                service.Features = ConvertFeaturesToJson(model.Features);
                service.IsPopular = model.IsPopular; // ✅ THÊM
                service.IsActive = model.IsActive; // ✅ Sửa từ Status == "Active"
                service.DisplayOrder = model.DisplayOrder; // ✅ THÊM
                service.UpdatedAt = DateTime.UtcNow;
                // ❌ BỎ: IconClass

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating service: {ex.Message}");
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
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting service: {ex.Message}");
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
                service.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error toggling service status: {ex.Message}");
                return false;
            }
        }

        #region Helper Methods

        /// <summary>
        /// Parse Features từ JSON string thành List<string>
        /// </summary>
        private static List<string> ParseFeatures(string? featuresJson)
        {
            if (string.IsNullOrWhiteSpace(featuresJson))
                return new List<string>();

            try
            {
                // Nếu là JSON array
                if (featuresJson.TrimStart().StartsWith("["))
                {
                    var features = JsonSerializer.Deserialize<List<string>>(featuresJson);
                    return features ?? new List<string>();
                }

                // Nếu là string với delimiter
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

        /// <summary>
        /// Convert List<string> thành JSON string
        /// </summary>
        private static string ConvertFeaturesToJson(List<string> features)
        {
            if (features == null || !features.Any())
                return "[]";

            return JsonSerializer.Serialize(features);
        }

        /// <summary>
        /// Generate URL-friendly slug từ tên service
        /// </summary>
        private static string GenerateSlug(string text)
        {
            text = text.ToLower().Trim();
            
            // Remove Vietnamese accents
            text = System.Text.RegularExpressions.Regex.Replace(text, "[áàảãạăắằẳẵặâấầẩẫậ]", "a");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[éèẻẽẹêếềểễệ]", "e");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[íìỉĩị]", "i");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[óòỏõọôốồổỗộơớờởỡợ]", "o");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[úùủũụưứừửữự]", "u");
            text = System.Text.RegularExpressions.Regex.Replace(text, "[ýỳỷỹỵ]", "y");
            text = System.Text.RegularExpressions.Regex.Replace(text, "đ", "d");
            
            // Replace spaces with hyphens
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", "-");
            
            // Remove non-alphanumeric characters except hyphens
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\-]", "");
            
            // Remove duplicate hyphens
            text = System.Text.RegularExpressions.Regex.Replace(text, @"-+", "-");
            
            return text.Trim('-');
        }

        /// <summary>
        /// Format giá theo currency
        /// </summary>
        private static string FormatPrice(decimal price, string? currency)
        {
            var currencyUpper = (currency ?? "VND").ToUpper();

            return currencyUpper switch
            {
                "VND" or "VNĐ" => $"{price:N0}".Replace(",", ".") + " VNĐ",
                "USD" or "$" => $"${price:N2}",
                "EUR" or "€" => $"€{price:N2}",
                _ => $"{price:N2} {currency}"
            };
        }

        #endregion
    }
}