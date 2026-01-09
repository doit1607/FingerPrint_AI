namespace FinAI.ViewModels
{
    public class ServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PricingModel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string IconClass { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new();
        public int TotalSubscribers { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class ServiceManagementViewModel
    {
        public List<ServiceDto> Services { get; set; } = new();
        public int TotalServices { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";
        public string StatusFilter { get; set; } = "All";
    }

    // DTO cho tạo service mới
    public class CreateServiceViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PricingModel { get; set; } = "Monthly";
        public string Status { get; set; } = "Active";
        public string IconClass { get; set; } = "bi-star";
        public List<string> Features { get; set; } = new();
    }

    // DTO cho chỉnh sửa service
    public class EditServiceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PricingModel { get; set; } = "Monthly";
        public string Status { get; set; } = "Active";
        public string IconClass { get; set; } = "bi-star";
        public List<string> Features { get; set; } = new();
    }

    // DTO cho API tạo/cập nhật service (dùng trong AdminController)
    public class CreateServiceDto
    {
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
        public List<string> Features { get; set; } = new();
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class UpdateServiceDto
    {
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public decimal Price { get; set; }
        public string? Currency { get; set; }
        public List<string> Features { get; set; } = new();
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }
    }
}