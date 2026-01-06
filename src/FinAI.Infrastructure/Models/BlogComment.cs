using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class BlogComment
{
    public int CommentId { get; set; }

    public int PostId { get; set; }

    public int UserId { get; set; }

    public int? ParentCommentId { get; set; }

    public string Content { get; set; } = null!;

    public bool IsApproved { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<BlogComment> InverseParentComment { get; set; } = new List<BlogComment>();

    public virtual BlogComment? ParentComment { get; set; }

    public virtual BlogPost Post { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
