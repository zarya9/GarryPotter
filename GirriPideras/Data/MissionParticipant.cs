using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class MissionParticipant
{
    public int IdMp { get; set; }

    public int? MissionId { get; set; }

    public int? WizardId { get; set; }

    public int? MissionRoleId { get; set; }

    public virtual RustyMission? Mission { get; set; }

    public virtual MissionRole? MissionRole { get; set; }

    public virtual Wizard? Wizard { get; set; }
}
