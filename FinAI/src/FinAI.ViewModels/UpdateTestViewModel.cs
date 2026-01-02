using System.ComponentModel.DataAnnotations;

namespace FinAI.ViewModels
{
    public class UpdateTestViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Tiêu đề phải có độ dài từ 5-200 ký tự")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả không được để trống")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Mô tả phải có độ dài từ 10-1000 ký tự")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Độ khó không được để trống")]
        public string Difficulty { get; set; } = "Medium";

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public string Status { get; set; } = "Draft";

        [Range(1, int.MaxValue, ErrorMessage = "Số câu hỏi phải lớn hơn 0")]
        public int QuestionCount { get; set; }

        [Range(1, 1440, ErrorMessage = "Thời gian làm bài phải từ 1-1440 phút")]
        public int Duration { get; set; }

        public string? Instructions { get; set; }
    }
}