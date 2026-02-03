using System;

namespace FinAI.ViewModels
{
    public class BlogCategoryViewModel
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public string CategorySlug { get; set; } = null!;
        public string? Description { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
