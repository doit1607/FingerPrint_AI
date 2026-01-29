using System;
using System.Collections.Generic;

namespace FinAI.Infrastructure.Models;

public partial class Career
{
    public Guid CareerId { get; set; }

    public Guid IndustryId { get; set; }

    public string CareerName { get; set; } = null!;

    public string? Description { get; set; }

    public string? AverageSalary { get; set; }

    public virtual CareerIndustry Industry { get; set; } = null!;

    public virtual ICollection<ReportCareerRecommendation> ReportCareerRecommendations { get; set; } = new List<ReportCareerRecommendation>();
}
