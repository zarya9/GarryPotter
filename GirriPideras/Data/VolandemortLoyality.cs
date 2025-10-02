using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class VolandemortLoyality
{
    public int IdVl { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Wizard> Wizards { get; set; } = new List<Wizard>();
}
