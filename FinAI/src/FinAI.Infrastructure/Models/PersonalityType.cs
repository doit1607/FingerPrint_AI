using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class PersonalityType
{
    public int TypeId { get; set; }

    public int CategoryId { get; set; }

    public string TypeCode { get; set; } = null!;

    public string TypeName { get; set; } = null!;

    public string? TypeNickname { get; set; }

    public string? Description { get; set; }

    public string? Strengths { get; set; }

    public string? Weaknesses { get; set; }

    public string? CareerPaths { get; set; }

    public string? FamousPersons { get; set; }

    public string? IconClass { get; set; }

    public string? ColorCode { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual TestCategory Category { get; set; } = null!;
}
