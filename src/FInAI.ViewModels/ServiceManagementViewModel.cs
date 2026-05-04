namespace FinAI.ViewModels
{
    public class ServiceManagementViewModel
    {
        public List<ServiceDto> Services { get; set; } = new();
        public int TotalServices { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = string.Empty;
        public string StatusFilter { get; set; } = string.Empty;
    }

    public class ServiceDto
    {
        public Guid Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; } 
        public string Currency { get; set; } = "VND";
        public string? ServiceType { get; set; }
        public int? DurationDay { get; set; }
        public bool IsActive { get; set; }
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; } 
        public string FormattedPrice { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new();
        public int TotalSubscribers { get; set; }

    }

    public class CreateServiceViewModel
    {
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? ServiceType { get; set; }
        public int? DurationDay { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPopular { get; set; } 
        public int DisplayOrder { get; set; } 
        public List<string> Features { get; set; } = new(); 

    }

    public class EditServiceViewModel
    {
        public Guid Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? ServiceType { get; set; }
        public int? DurationDay { get; set; } 
        public bool IsActive { get; set; } = true;
        public bool IsPopular { get; set; } 
        public int DisplayOrder { get; set; }
        public List<string> Features { get; set; } = new();

    }

    public class CreateServiceDto
    {
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string? Currency { get; set; }
        public int? DurationDay { get; set; }
        public string? ServiceType { get; set; }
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
        public decimal? OriginalPrice { get; set; }
        public string? Currency { get; set; }
        public int? DurationDay { get; set; }
        public string? ServiceType { get; set; }
        public bool IsActive { get; set; }


        public List<string> Features { get; set; } = new();
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }
    }
}