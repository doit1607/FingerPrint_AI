using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class TestCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string CategoryCode { get; set; } = null!;

    public string? Description { get; set; }

    public string? Icon { get; set; }

    public string? BannerImageUrl { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<PersonalityType> PersonalityTypes { get; set; } = new List<PersonalityType>();

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}
