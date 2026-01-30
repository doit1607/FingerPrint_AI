using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class CareerIndustry
{
    public Guid IndustryId { get; set; }

    public string IndustryName { get; set; } = null!;

    public string? IndustryCode { get; set; }

    public virtual ICollection<Career> Careers { get; set; } = new List<Career>();
}
