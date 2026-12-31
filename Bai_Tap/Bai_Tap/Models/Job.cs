using System;
using System.Collections.Generic;

namespace Bai_Tap.Models;

public partial class Job
{
    public int JobId { get; set; }

    public string JobTitle { get; set; } = null!;

    public string? JobDescription { get; set; }

    public int RequiredSkillId { get; set; }

    public int RequiredExperience { get; set; }

    public decimal RequiredMaxSalary { get; set; }

    public virtual Skill RequiredSkill { get; set; } = null!;
}
