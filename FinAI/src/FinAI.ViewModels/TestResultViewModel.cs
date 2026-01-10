namespace FinAI.ViewModels;

public class TestResultViewModel
{
    public int SessionId { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public string? TypeName { get; set; }
    public string? TypeNickname { get; set; }
    public string? Description { get; set; }
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> Careers { get; set; } = new();
    public List<string> FamousPersons { get; set; } = new();
    public List<string> WorkStyle { get; set; } = new();
    public int? TotalScore { get; set; }
    public Dictionary<string, int> ScoreDimensions { get; set; } = new();
    public int TimeSpent { get; set; }
    public string? IconClass { get; set; }
    public string? ColorCode { get; set; }
    public string? ImageUrl { get; set; }
}

public class SubmitTestRequest
{
    public int TestId { get; set; }
    public int? UserId { get; set; }
    public Dictionary<int, int> Answers { get; set; } = new();
    public int TimeSpent { get; set; }
}