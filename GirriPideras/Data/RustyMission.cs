using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class RustyMission
{
    public int IdMission { get; set; }

    public string? Title { get; set; }

    public string? StartLoc { get; set; }

    public string? EndLoc { get; set; }

    public DateOnly? Date { get; set; }

    public bool? Success { get; set; }

    public virtual ICollection<MissionParticipant> MissionParticipants { get; set; } = new List<MissionParticipant>();

    public virtual ICollection<WizardAchievment> WizardAchievments { get; set; } = new List<WizardAchievment>();
}
