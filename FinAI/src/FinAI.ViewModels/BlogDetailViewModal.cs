// File: ViewModels/BlogDetailViewModel.cs
namespace FinAI.ViewModels
{
    public class BlogDetailViewModel
    {
        public BlogPostDetailDto Post { get; set; }
        public List<BlogCommentDto> Comments { get; set; } = new List<BlogCommentDto>();
        public List<RelatedPostDto> RelatedPosts { get; set; } = new List<RelatedPostDto>();
        public int TotalComments { get; set; }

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

    public class BlogCommentDto
    {
        public Guid Id { get; set; }
        public Guid? ParentCommentId { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public string UserAvatar { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Likes { get; set; }
        public bool IsAuthor { get; set; }
        public bool CanEdit { get; set; } 
        public bool CanDelete { get; set; }
        public List<BlogCommentDto> Replies { get; set; } = new List<BlogCommentDto>();
    }
}