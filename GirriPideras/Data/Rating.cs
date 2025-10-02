using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class Rating
{
    public int IdRating { get; set; }

    public int? WizardId { get; set; }

    public int? Rating1 { get; set; }

    public DateOnly? CalculatingAt { get; set; }

    public string? Reason { get; set; }

    public virtual Wizard? Wizard { get; set; }
}
