using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class WizardAchievment
{
    public int IdWa { get; set; }

    public int? WizardId { get; set; }

    public int? AchievmentId { get; set; }

    public DateOnly? Date { get; set; }

    public string? Description { get; set; }

    public bool? Approved { get; set; }

    public int? ApprovedId { get; set; }

    public int? RustyMissionId { get; set; }

    public virtual Achievment? Achievment { get; set; }

    public virtual Wizard? ApprovedNavigation { get; set; }

    public virtual RustyMission? RustyMission { get; set; }

    public virtual Wizard? Wizard { get; set; }
}
