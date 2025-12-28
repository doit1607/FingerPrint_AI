namespace FinAI.ViewModels
{
    public class MBTIQuestionManagementViewModel
    {
        public List<MBTIQuestionDto> Questions { get; set; } = new();
        public int TotalQuestions { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; } = 20;
        public string SearchTerm { get; set; } = string.Empty;
        public string DimensionFilter { get; set; } = "All";
        public Dictionary<string, int> DimensionCounts { get; set; } = new();
    }

    public class MBTIQuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Dimension { get; set; } = string.Empty; // EI, IE, SN, NS, TF, FT, JP, PJ
        public List<string> Answers { get; set; } = new() { "Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý" };
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CreateMBTIQuestionViewModel
    {
        public string Text { get; set; } = string.Empty;
        public string Dimension { get; set; } = "EI";
        public List<string> Answers { get; set; } = new() { "Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý" };
        public int OrderIndex { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class EditMBTIQuestionViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Dimension { get; set; } = string.Empty;
        public List<string> Answers { get; set; } = new();
        public int OrderIndex { get; set; }
        public bool IsActive { get; set; }
    }
}