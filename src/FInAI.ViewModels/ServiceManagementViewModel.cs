namespace FinAI.ViewModels
{
    public class ServiceManagementViewModel
    {
        public List<ServiceDto> Services { get; set; } = new();
        public int TotalServices { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";
        public string StatusFilter { get; set; } = "All";
    }

    public class ServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string PricingModel { get; set; } = "Monthly"; // Monthly, Yearly, One-time
        public string Status { get; set; } = "Active";
        public int TotalSubscribers { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string IconClass { get; set; } = "bi-gear";
        public List<string> Features { get; set; } = new();
    }

    public class CreateServiceViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Financial Analysis";
        public decimal Price { get; set; }
        public string PricingModel { get; set; } = "Monthly";
        public string Status { get; set; } = "Active";
        public string IconClass { get; set; } = "bi-gear";
        public List<string> Features { get; set; } = new();
    }

    public class EditServiceViewModel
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
    }
}