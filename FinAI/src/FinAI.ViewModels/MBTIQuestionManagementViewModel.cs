using System.ComponentModel.DataAnnotations;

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
        
        // ✅ THÊM: Chi tiết đầy đủ của Answer Options
        public List<MBTIAnswerOptionDto> AnswerOptions { get; set; } = new();
        
        public int OrderIndex { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // ✅ THÊM: DTO cho Answer Option
    public class MBTIAnswerOptionDto
    {
        public int OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public string OptionValue { get; set; } = string.Empty; // E, I, S, N, T, F, J, P
        public int ScoreValue { get; set; } // 3, 2, 1, 0
        public int DisplayOrder { get; set; }
    }

    public class CreateMBTIQuestionViewModel
    {
        [Required(ErrorMessage = "Nội dung câu hỏi không được để trống")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Câu hỏi phải có độ dài từ 10-500 ký tự")]
        public string Text { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Chiều đo không được để trống")]
        [RegularExpression(@"^(EI|IE|SN|NS|TF|FT|JP|PJ)$", ErrorMessage = "Chiều đo phải là một trong: EI, IE, SN, NS, TF, FT, JP, PJ")]
        public string Dimension { get; set; } = "EI";
        
        [Required(ErrorMessage = "Phải có ít nhất 2 đáp án")]
        [MinLength(2, ErrorMessage = "Phải có ít nhất 2 đáp án")]
        [MaxLength(10, ErrorMessage = "Tối đa 10 đáp án")]
        public List<string> Answers { get; set; } = new() { "Rất đồng ý", "Đồng ý", "Không đồng ý", "Rất không đồng ý" };
        
        [Range(0, int.MaxValue, ErrorMessage = "Thứ tự hiển thị phải >= 0")]
        public int OrderIndex { get; set; }
        
        public bool IsActive { get; set; } = true;
    }

    public class EditMBTIQuestionViewModel
    {
        [Required(ErrorMessage = "ID câu hỏi không được để trống")]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Nội dung câu hỏi không được để trống")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Câu hỏi phải có độ dài từ 10-500 ký tự")]
        public string Text { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Chiều đo không được để trống")]
        [RegularExpression(@"^(EI|IE|SN|NS|TF|FT|JP|PJ)$", ErrorMessage = "Chiều đo phải là một trong: EI, IE, SN, NS, TF, FT, JP, PJ")]
        public string Dimension { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Phải có ít nhất 2 đáp án")]
        [MinLength(2, ErrorMessage = "Phải có ít nhất 2 đáp án")]
        [MaxLength(10, ErrorMessage = "Tối đa 10 đáp án")]
        public List<string> Answers { get; set; } = new();
        
        [Range(0, int.MaxValue, ErrorMessage = "Thứ tự hiển thị phải >= 0")]
        public int OrderIndex { get; set; }
        
        public bool IsActive { get; set; }
    }
}