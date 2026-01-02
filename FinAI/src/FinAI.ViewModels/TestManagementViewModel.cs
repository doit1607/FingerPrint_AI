namespace FinAI.ViewModels
{
    public class TestManagementViewModel
    {
        public List<TestViewModel> Tests { get; set; } = new();
        public int TotalTests { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 12;

        // Filters
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";
        public string StatusFilter { get; set; } = "All";
        public string DifficultyFilter { get; set; } = "All";
    }

    public class TestViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = "Draft"; // Active, Draft, Archived
        public string Difficulty { get; set; } = "Medium"; // Easy, Medium, Hard
        public int QuestionCount { get; set; }
        public int Duration { get; set; } // Minutes
        public int TotalAttempts { get; set; }
        public decimal CompletionRate { get; set; } // 0-100
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? Instructions { get; set; } // Thêm property này
    }
}