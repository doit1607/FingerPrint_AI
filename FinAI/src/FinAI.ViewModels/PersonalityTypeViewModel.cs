using System.ComponentModel.DataAnnotations;

namespace FinAI.ViewModels;

public class PersonalityTypeViewModel
{
    public Guid TypeId { get; set; }

    [Display(Name = "Danh mục")]
    public Guid CategoryId { get; set; }
    public string? CategoryName { get; set; }

    [Required(ErrorMessage = "Mã loại là bắt buộc")]
    [StringLength(10, ErrorMessage = "Mã loại không được quá 10 ký tự")]
    [Display(Name = "Mã loại (VD: INTJ, ESFP)")]
    public string TypeCode { get; set; } = null!;

    [Required(ErrorMessage = "Tên loại là bắt buộc")]
    [StringLength(100)]
    [Display(Name = "Tên loại")]
    public string TypeName { get; set; } = null!;

    [StringLength(100)]
    [Display(Name = "Biệt danh")]
    public string? TypeNickname { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Điểm mạnh (JSON array)")]
    public string? Strengths { get; set; }

    [Display(Name = "Điểm yếu (JSON array)")]
    public string? Weaknesses { get; set; }

    [Display(Name = "Nghề nghiệp phù hợp (JSON array)")]
    public string? CareerPaths { get; set; }

    [Display(Name = "Người nổi tiếng (JSON array)")]
    public string? FamousPersons { get; set; }

    [StringLength(50)]
    [Display(Name = "Icon CSS Class")]
    public string? IconClass { get; set; }

    [StringLength(20)]
    [Display(Name = "Mã màu (VD: #FF5733)")]
    public string? ColorCode { get; set; }

    [StringLength(255)]
    [Display(Name = "URL hình ảnh")]
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreatePersonalityTypeViewModel
{
    [Required]
    [Display(Name = "Danh mục")]
    public Guid CategoryId { get; set; }

    [Required]
    [StringLength(10)]
    [Display(Name = "Mã loại (VD: INTJ)")]
    public string TypeCode { get; set; } = null!;

    [Required]
    [StringLength(100)]
    [Display(Name = "Tên loại")]
    public string TypeName { get; set; } = null!;

    [StringLength(100)]
    [Display(Name = "Biệt danh")]
    public string? TypeNickname { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Điểm mạnh (mỗi dòng 1 mục)")]
    public string? StrengthsText { get; set; }

    [Display(Name = "Điểm yếu (mỗi dòng 1 mục)")]
    public string? WeaknessesText { get; set; }

    [Display(Name = "Nghề nghiệp (mỗi dòng 1 mục)")]
    public string? CareerPathsText { get; set; }

    [Display(Name = "Người nổi tiếng (mỗi dòng 1 mục)")]
    public string? FamousPersonsText { get; set; }

    [StringLength(50)]
    [Display(Name = "Icon Class")]
    public string? IconClass { get; set; }

    [StringLength(20)]
    [Display(Name = "Mã màu")]
    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "Mã màu không hợp lệ (VD: #FF5733)")]
    public string? ColorCode { get; set; }

    [StringLength(255)]
    [Display(Name = "URL hình ảnh")]
    public string? ImageUrl { get; set; }
}

public class UpdatePersonalityTypeViewModel : CreatePersonalityTypeViewModel
{
    public Guid TypeId { get; set; }
}

public class PersonalityTypeManagementViewModel
{
    public List<PersonalityTypeViewModel> PersonalityTypes { get; set; } = new();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public string? SearchTerm { get; set; }
    public Guid? CategoryFilter { get; set; }
    public List<TestCategoryViewModel> Categories { get; set; } = new();
}