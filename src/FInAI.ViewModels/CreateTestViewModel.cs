using System.ComponentModel.DataAnnotations;

namespace FinAI.ViewModels
{
    public class CreateTestViewModel
    {
        [Required(ErrorMessage = "Tên bài test không được để trống")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Tên bài test phải có độ dài từ 5-200 ký tự")]
        public string TestName { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        public Guid CategoryId { get; set; } 

        [Range(1, 1440, ErrorMessage = "Thời gian làm bài phải từ 1-1440 phút")]
        public int? DurationMinutes { get; set; }

        public string? Instructions { get; set; } 

        public bool IsActive { get; set; } = true;

        // ❌ BỎ: Difficulty, Status
    }
}