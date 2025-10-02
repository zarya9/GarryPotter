using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class Faculty
{
    public int IdFaculty { get; set; }

    public string? Name { get; set; }

    public string? ColorCode { get; set; }

    public string? EmblemUrl { get; set; }

    public virtual ICollection<Wizard> Wizards { get; set; } = new List<Wizard>();
}
