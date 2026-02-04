// File: ViewModels/BlogDetailViewModel.cs
namespace FinAI.ViewModels
{
    public class BlogDetailViewModel
    {
        public BlogPostDetailDto Post { get; set; }
        public List<RelatedPostDto> RelatedPosts { get; set; } = new List<RelatedPostDto>();

        public bool IsAuthenticated { get; set; }
        public string? CurrentUserName { get; set; }
        public string? CurrentUserAvatar { get; set; }
    }

    public class BlogPostDetailDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? Excerpt { get; set; }
        public string? FeaturedImage { get; set; }
        public string Category { get; set; }
        public string AuthorName { get; set; }
        public DateTime? PublishedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int Views { get; set; }
    }

    public class RelatedPostDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string FeaturedImage { get; set; }
        public string Category { get; set; }
        public DateTime? PublishedAt { get; set; }
    }
}