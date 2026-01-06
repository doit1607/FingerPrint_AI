namespace FinAI.ViewModels
{
    public class TestDetailViewModel
    {
        public int TestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalQuestions { get; set; }
        public int? DurationMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Statistics
        public int TotalAttempts { get; set; }
        public decimal CompletionRate { get; set; }

        // Questions
        public List<QuestionDetailViewModel> Questions { get; set; } = new();

        // Filters & Pagination
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 10;
    }
}