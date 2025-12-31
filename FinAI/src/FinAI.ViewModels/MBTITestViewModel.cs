namespace FinAI.ViewModels
{
    // ViewModel cho câu hỏi trong test
    public class MBTITestQuestionViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionCategory { get; set; } = string.Empty; // EI, SN, TF, JP
        public int DisplayOrder { get; set; }
        public List<MBTIAnswerOptionViewModel> Options { get; set; } = new();
    }

    // ViewModel cho lựa chọn trả lời
    public class MBTIAnswerOptionViewModel
    {
        public int OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public string OptionValue { get; set; } = string.Empty; // E, I, S, N, T, F, J, P
        public int ScoreValue { get; set; }
        public int DisplayOrder { get; set; }
    }

    // ViewModel cho kết quả test
    public class MBTITestResultViewModel
    {
        public string TypeCode { get; set; } = string.Empty; // INTJ, ENTP, etc.
        public string TypeName { get; set; } = string.Empty;
        public string TypeNickname { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = new();
        public List<string> Weaknesses { get; set; } = new();
        public List<string> Careers { get; set; } = new();
        public List<string> WorkStyle { get; set; } = new();
        public string IconClass { get; set; } = string.Empty;
        public string ColorCode { get; set; } = string.Empty;
        
        // Điểm số chi tiết
        public Dictionary<string, int> Scores { get; set; } = new();
    }

    // ViewModel để submit bài test
    public class SubmitMBTITestViewModel
    {
        public int? UserId { get; set; }
        public Dictionary<int, int> Answers { get; set; } = new(); // QuestionId => OptionId
        public int TimeSpent { get; set; } // Thời gian làm bài (giây)
    }

    // Response khi submit test
    public class MBTITestSubmissionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? SessionId { get; set; }
        public MBTITestResultViewModel? Result { get; set; }
    }
}
