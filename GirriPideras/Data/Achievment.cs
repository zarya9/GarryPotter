using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class Achievment
{
    public int IdAchievment { get; set; }

    public string? Name { get; set; }

    public int? Points { get; set; }

    public int? Categoryid { get; set; }

    public virtual AchievCat? Category { get; set; }

    public virtual ICollection<WizardAchievment> WizardAchievments { get; set; } = new List<WizardAchievment>();
}
