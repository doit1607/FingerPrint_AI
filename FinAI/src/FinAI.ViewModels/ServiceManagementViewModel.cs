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
        public int Id { get; set; }
        public string ServiceName { get; set; } = string.Empty; // ✅ Sửa từ "Name"
        public string? Description { get; set; } // ✅ Đúng
        public decimal Price { get; set; } // ✅ Đúng
        public string Currency { get; set; } = "VND"; // ✅ THÊM (có trong Model)
        public string? ServiceType { get; set; } // ✅ THÊM (có trong Model)
        public int? DurationDay { get; set; } // ✅ THÊM (có trong Model - mới thêm)
        public bool IsActive { get; set; } // ✅ Sửa từ "Status"
        public bool IsPopular { get; set; } // ✅ THÊM (có trong Model)
        public int DisplayOrder { get; set; } // ✅ THÊM (có trong Model)
        public DateTime CreatedAt { get; set; } // ✅ Đúng
        public DateTime UpdatedAt { get; set; } // ✅ Đúng

        // ViewModel-specific fields
        public string FormattedPrice { get; set; } = string.Empty; // ✅ GIỮ - hiển thị
        public List<string> Features { get; set; } = new(); // ✅ GIỮ - parse từ Model.Features (string)
        public int TotalSubscribers { get; set; } // ✅ GIỮ - tính từ UserSubscriptions

        // ❌ BỎ: Category, PricingModel, IconClass (KHÔNG có trong Model Service)
    }

    public class CreateServiceViewModel
    {
        public string ServiceName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? ServiceType { get; set; }
        public int? DurationDay { get; set; } // ✅ THÊM
        public bool IsActive { get; set; } = true; // ✅ THÊM
        public bool IsPopular { get; set; } // ✅ THÊM
        public int DisplayOrder { get; set; } // ✅ THÊM
        public List<string> Features { get; set; } = new(); // ✅ GIỮ - convert sang string

    }

    public class EditServiceViewModel
    {
        public int Id { get; set; }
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
        public string? Currency { get; set; }
        public int? DurationDay { get; set; }
        public string? ServiceType { get; set; }
        public bool IsActive { get; set; }


        public List<string> Features { get; set; } = new();
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }
    }
}