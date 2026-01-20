namespace FinAI.ViewModels
{
    public class TestManagementViewModel
    {
        public List<TestViewModel> Tests { get; set; } = new();
        public int TotalTests { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 12;
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";

    }

    public class TestViewModel
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty; 
        public string? Description { get; set; }
        public string CategoryName { get; set; } = string.Empty; 
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
        public int TotalQuestions { get; set; }
        public int? DurationMinutes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? Instructions { get; set; }
        public int TotalAttempts { get; set; } 
        public decimal CompletionRate { get; set; } // ✅ GIỮ - tính toán
    }
}