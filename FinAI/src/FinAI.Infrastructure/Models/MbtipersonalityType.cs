using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class MbtipersonalityType
{
    public int TypeId { get; set; }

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

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
