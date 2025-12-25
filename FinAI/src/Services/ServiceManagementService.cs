using FinAI.ViewModels;

namespace Services
{
    public class ServiceManagementService : IServiceManagementService
    {
        // Mock data - Thay thế bằng database context thực tế
        private static List<ServiceDto> _services = new()
        {
            new ServiceDto 
            { 
                Id = 1, 
                Name = "AI Financial Advisor", 
                Description = "Advanced AI-powered financial planning and investment advice",
                Category = "AI Services",
                Price = 99.99m,
                PricingModel = "Monthly",
                Status = "Active",
                TotalSubscribers = 1250,
                CreatedAt = DateTime.Now.AddMonths(-12),
                UpdatedAt = DateTime.Now.AddDays(-5),
                IconClass = "bi-robot",
                Features = new List<string> { "24/7 AI Support", "Portfolio Analysis", "Investment Recommendations" }
            },
            new ServiceDto 
            { 
                Id = 2, 
                Name = "Portfolio Management", 
                Description = "Professional portfolio tracking and management tools",
                Category = "Financial Analysis",
                Price = 49.99m,
                PricingModel = "Monthly",
                Status = "Active",
                TotalSubscribers = 2340,
                CreatedAt = DateTime.Now.AddMonths(-10),
                UpdatedAt = DateTime.Now.AddDays(-3),
                IconClass = "bi-briefcase",
                Features = new List<string> { "Real-time Tracking", "Performance Reports", "Risk Analysis" }
            },
            new ServiceDto 
            { 
                Id = 3, 
                Name = "Tax Optimization", 
                Description = "Smart tax planning and optimization strategies",
                Category = "Tax Services",
                Price = 79.99m,
                PricingModel = "Yearly",
                Status = "Active",
                TotalSubscribers = 890,
                CreatedAt = DateTime.Now.AddMonths(-8),
                UpdatedAt = DateTime.Now.AddDays(-7),
                IconClass = "bi-calculator",
                Features = new List<string> { "Tax Planning", "Deduction Finder", "Filing Assistance" }
            },
            new ServiceDto 
            { 
                Id = 4, 
                Name = "Crypto Trading Bot", 
                Description = "Automated cryptocurrency trading with AI algorithms",
                Category = "Trading",
                Price = 149.99m,
                PricingModel = "Monthly",
                Status = "Inactive",
                TotalSubscribers = 456,
                CreatedAt = DateTime.Now.AddMonths(-6),
                UpdatedAt = DateTime.Now.AddDays(-15),
                IconClass = "bi-currency-bitcoin",
                Features = new List<string> { "Automated Trading", "Risk Management", "Multi-Exchange Support" }
            },
            new ServiceDto 
            { 
                Id = 5, 
                Name = "Business Analytics", 
                Description = "Comprehensive business intelligence and analytics platform",
                Category = "Analytics",
                Price = 199.99m,
                PricingModel = "Monthly",
                Status = "Active",
                TotalSubscribers = 678,
                CreatedAt = DateTime.Now.AddMonths(-5),
                UpdatedAt = DateTime.Now.AddDays(-2),
                IconClass = "bi-graph-up",
                Features = new List<string> { "Custom Reports", "Data Visualization", "Predictive Analytics" }
            }
        };

        public async Task<ServiceManagementViewModel> GetServicesAsync(int page, int pageSize, string searchTerm, string categoryFilter, string statusFilter)
        {
            await Task.Delay(100);

            var query = _services.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                        s.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (categoryFilter != "All")
            {
                query = query.Where(s => s.Category == categoryFilter);
            }

            if (statusFilter != "All")
            {
                query = query.Where(s => s.Status == statusFilter);
            }

            var totalServices = query.Count();
            var totalPages = (int)Math.Ceiling(totalServices / (double)pageSize);

            var services = query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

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
            await Task.Delay(50);
            return _services.FirstOrDefault(s => s.Id == id);
        }

        public async Task<bool> CreateServiceAsync(CreateServiceViewModel model)
        {
            await Task.Delay(100);
            
            var newService = new ServiceDto
            {
                Id = _services.Max(s => s.Id) + 1,
                Name = model.Name,
                Description = model.Description,
                Category = model.Category,
                Price = model.Price,
                PricingModel = model.PricingModel,
                Status = model.Status,
                IconClass = model.IconClass,
                Features = model.Features,
                TotalSubscribers = 0,
                CreatedAt = DateTime.Now,
                UpdatedAt = null
            };

            _services.Add(newService);
            return true;
        }

        public async Task<bool> UpdateServiceAsync(EditServiceViewModel model)
        {
            await Task.Delay(100);
            
            var service = _services.FirstOrDefault(s => s.Id == model.Id);
            if (service == null) return false;

            service.Name = model.Name;
            service.Description = model.Description;
            service.Category = model.Category;
            service.Price = model.Price;
            service.PricingModel = model.PricingModel;
            service.Status = model.Status;
            service.IconClass = model.IconClass;
            service.Features = model.Features;
            service.UpdatedAt = DateTime.Now;

            return true;
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            await Task.Delay(100);
            var service = _services.FirstOrDefault(s => s.Id == id);
            if (service == null) return false;

            _services.Remove(service);
            return true;
        }

        public async Task<bool> ToggleServiceStatusAsync(int id)
        {
            await Task.Delay(100);
            var service = _services.FirstOrDefault(s => s.Id == id);
            if (service == null) return false;

            service.Status = service.Status == "Active" ? "Inactive" : "Active";
            service.UpdatedAt = DateTime.Now;
            return true;
        }
    }
}