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
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Excerpt { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string FeaturedImage { get; set; } = "/images/blog-placeholder.jpg";
        public string Category { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorAvatar { get; set; } = "/images/default-avatar.png";
        public string Status { get; set; } = "Draft"; // Draft, Published, Scheduled
        public int Views { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsFeatured { get; set; }
    }

    public class CreateBlogPostViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Excerpt { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string FeaturedImage { get; set; } = string.Empty;
        public string Category { get; set; } = "Finance";
        public List<string> Tags { get; set; } = new();
        public string Status { get; set; } = "Draft";
        public bool IsFeatured { get; set; }
        public DateTime? SchedulePublishDate { get; set; }
    }

    public class EditBlogPostViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Excerpt { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string FeaturedImage { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public string Status { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public DateTime? SchedulePublishDate { get; set; }
    }
}