using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class Spell1
{
    public int IdSpell { get; set; }

    public string? Name { get; set; }

    public int? Difficult { get; set; }

    public virtual ICollection<WizardSpell> WizardSpells { get; set; } = new List<WizardSpell>();
}
