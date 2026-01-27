namespace FinAI.ViewModels
{
    /// <summary>
    /// ViewModel for displaying a single VARK style
    /// </summary>
    public class VARKStyleViewModel
    {
        public Guid StyleId { get; set; }
        public string StyleCode { get; set; } = string.Empty; // V, A, R, K
        public string StyleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string? LearningTips { get; set; }
        public string? Weaknesses { get; set; }
        public string? Tools { get; set; }
        public string? Advice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    public class VARKStyleManagementViewModel
    {
        public List<VARKStyleViewModel> VARKStyles { get; set; } = new();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public string? SearchTerm { get; set; }
    }
    public class CreateVARKStyleViewModel
    {
        public string StyleCode { get; set; } = string.Empty;
        public string StyleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string? LearningTipsText { get; set; }
        public string? WeaknessesText { get; set; }
        public string? ToolsText { get; set; }
        public string? AdviceText { get; set; }
    }
    public class UpdateVARKStyleViewModel
    {
        public Guid StyleId { get; set; }
        public string StyleCode { get; set; } = string.Empty;
        public string StyleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string? LearningTipsText { get; set; }
        public string? WeaknessesText { get; set; }
        public string? ToolsText { get; set; }
        public string? AdviceText { get; set; }
    }
}