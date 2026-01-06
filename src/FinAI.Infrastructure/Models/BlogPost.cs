using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class BlogPost
{
    public int PostId { get; set; }

    public int CategoryId { get; set; }

    public int AuthorId { get; set; }

    public string Title { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Excerpt { get; set; }

    public string Content { get; set; } = null!;

    public string? FeaturedImageUrl { get; set; }

    public string? ReadTime { get; set; }

    public int ViewCount { get; set; }

    public int LikeCount { get; set; }

    public string Status { get; set; } = null!;

    public bool IsFeatured { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ICollection<BlogComment> BlogComments { get; set; } = new List<BlogComment>();

    public virtual BlogCategory Category { get; set; } = null!;
}
