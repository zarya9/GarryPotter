using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class MissionRole
{
    public int IdMissionRole { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<MissionParticipant> MissionParticipants { get; set; } = new List<MissionParticipant>();
}
