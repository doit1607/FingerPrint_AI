using System.ComponentModel.DataAnnotations;

namespace FinAI.ViewModels
{
    public class CreateQuestionViewModel
    {
        [Required]
        public int TestId { get; set; }

        [Required(ErrorMessage = "Nội dung câu hỏi không được để trống")]
        public string QuestionText { get; set; } = string.Empty;

        public string QuestionType { get; set; } = "SingleChoice";

        public string? QuestionCategory { get; set; }

        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;

        public bool IsRequired { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public List<CreateAnswerOptionViewModel> AnswerOptions { get; set; } = new();
    }

    public class UpdateQuestionViewModel
    {
        public int QuestionId { get; set; }

        public int TestId { get; set; }

        [Required(ErrorMessage = "Nội dung câu hỏi không được để trống")]
        public string QuestionText { get; set; } = string.Empty;

        public string QuestionType { get; set; } = "SingleChoice";

        public string? QuestionCategory { get; set; }

        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsRequired { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public List<UpdateAnswerOptionViewModel> AnswerOptions { get; set; } = new();
    }

    public class CreateAnswerOptionViewModel
    {
        public string OptionText { get; set; } = string.Empty;
        public string? OptionValue { get; set; }
        public int PointValue { get; set; } = 0;
        public string? ScoreDimension { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; } = 1;
    }

    public class UpdateAnswerOptionViewModel
    {
        public int? OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public string? OptionValue { get; set; }
        public int PointValue { get; set; } = 0;
        public string? ScoreDimension { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; } = 1;
    }

    public class QuestionDetailViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string QuestionType { get; set; } = string.Empty;
        public string? QuestionCategory { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsRequired { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<AnswerOptionViewModel> AnswerOptions { get; set; } = new();
    }

    public class AnswerOptionViewModel
    {
        public int OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public string? OptionValue { get; set; }
        public int PointValue { get; set; }
        public string? ScoreDimension { get; set; }
        public string? ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
    }
}