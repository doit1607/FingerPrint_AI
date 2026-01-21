namespace FinAI.ViewModels
{
    public class BlogManagementViewModel
    {
        public List<BlogPostDto> Posts { get; set; } = new();
        public int TotalPosts { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; } = 12;
        public string SearchTerm { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = "All";
        public string StatusFilter { get; set; } = "All";
        public string SortBy { get; set; } = "Latest";
    }

    public class BlogPostDto
    {
        public int PostId { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? FeaturedImageUrl { get; set; }
        public string? ReadTime { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty; 
        public string Status { get; set; } = "Draft";
        public int ViewCount { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsFeatured { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateBlogPostViewModel
    {
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? FeaturedImageUrl { get; set; }
        public string? ReadTime { get; set; }
        public string Status { get; set; } = "Draft";
        public bool IsFeatured { get; set; }
        public DateTime? PublishedAt { get; set; }
    }

    public class EditBlogPostViewModel
    {
        public int PostId { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public string Content { get; set; } = string.Empty;
        public string? FeaturedImageUrl { get; set; }
        public string? ReadTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}