namespace FinAI.ViewModels;

public class TestResultViewModel
{
    public Guid SessionId { get; set; }
    public Guid TestId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public int TimeSpent { get; set; }
    public int TotalQuestions { get; set; }
    public int AnsweredQuestions { get; set; }
    public int TotalScore { get; set; }
    public string? ResultTypeCode { get; set; }
    public PersonalityTypeResultDto? PersonalityType { get; set; }
    public List<DimensionDetailDto>? DetailedResults { get; set; }
    public Dictionary<string, int> DimensionScores { get; set; } = new();
    public List<AnswerDetailDto>? Answers { get; set; } = new();
    public bool IsCompleted { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string ResultSummary { get; set; } = string.Empty;
    public bool IsLocked { get; set; }
    public string? UpgradeUrl { get; set; }
}

public class DimensionDetailDto
{
    public string TypeCode { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty; 
    public string? Description { get; set; } 
    public int Score { get; set; } 
    public double Percentage { get; set; }
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> Methods { get; set; } = new();
    public List<string> Tools { get; set; } = new();
}

public class PersonalityTypeResultDto
{
    public Guid TypeId { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
    public string? TypeNickname { get; set; }
    public string? Description { get; set; }
    public List<string> Strengths { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<string> CareerPaths { get; set; } = new();
    public List<string> FamousPersons { get; set; } = new();
    public List<string> DevelopmentAdvice { get; set; } = new();
    public List<string> LearningTip { get; set; } = new();
    
    // Text fields for Holland test (not parsed as JSON arrays)
    public string? Advice { get; set; }
    public string? LearningTips { get; set; }
}

public class AnswerDetailDto
{
    public Guid QuestionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public Guid SelectedOptionId { get; set; }
    public string SelectedOptionText { get; set; } = string.Empty;
    public int PointValue { get; set; }
    public string? ScoreDimension { get; set; }
}

public class TestSessionViewModel
{
    public Guid SessionId { get; set; }
    public Guid TestId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted { get; set; }
    public int? TotalScore { get; set; }
    public string? ResultTypeCode { get; set; }
    public int TimeSpent { get; set; }
    public bool IsLocked { get; set; }
    public int TotalQuestions { get; set; }
    public int AnsweredQuestions { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string ResultSummary { get; set; } = string.Empty;
    public Dictionary<string, int> DimensionScores { get; set; } = new();
    public PersonalityTypeResultDto? PersonalityType { get; set; }
    public List<DimensionDetailDto>? DetailedResults { get; set; }
}

public class SubmitTestRequest
{
    public Guid TestId { get; set; }
    public Guid UserId { get; set; }
    public Dictionary<Guid, Guid> Answers { get; set; } = new();
    public int TimeSpent { get; set; }
}