using System;
using System.Collections.Generic;

namespace Bai_Tap.Models;

public partial class Skill
{
    public int SkillNo { get; set; }

    public string SkillName { get; set; } = null!;

    public virtual ICollection<Job> Jobs { get; set; } = new List<Job>();

    public virtual ICollection<Candidate> Cvnos { get; set; } = new List<Candidate>();
}
