using System;
using System.Collections.Generic;

namespace Bai_Tap.Models;

public partial class Candidate
{
    public int Cvno { get; set; }

    public string FullName { get; set; } = null!;

    public string EmailAddress { get; set; } = null!;

    public int? WorkExperienceYear { get; set; }

    public decimal? ExpectedSalary { get; set; }

    public virtual ICollection<Skill> SkillNos { get; set; } = new List<Skill>();
}
