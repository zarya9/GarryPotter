using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class WizardSpell
{
    public int IdWs { get; set; }

    public int? WizardId { get; set; }

    public int? SpellId { get; set; }

    public DateOnly? LearnAt { get; set; }

    public virtual Spell? Spell { get; set; }

    public virtual Wizard? Wizard { get; set; }
}
