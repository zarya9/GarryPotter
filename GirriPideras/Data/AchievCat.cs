using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class AchievCat
{
    public int IdAc { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Achievment> Achievments { get; set; } = new List<Achievment>();
}
