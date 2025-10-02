using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class Wizard
{
    public int IdWizard { get; set; }

    public int? UserId { get; set; }

    public string? Fname { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public int? FacultyId { get; set; }

    public int? MentorId { get; set; }

    public int? Vlid { get; set; }

    public bool? RustyAccess { get; set; }

    public string? AvatarUrl { get; set; }

    public bool? DarkMark { get; set; }

    public string? NumberGroup { get; set; }

    public virtual Faculty? Faculty { get; set; }

    public virtual Wizard? Mentor { get; set; }

    public virtual ICollection<Wizard> Mentees { get; set; } = new List<Wizard>();

    public virtual ICollection<MissionParticipant> MissionParticipants { get; set; } = new List<MissionParticipant>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual User? User { get; set; }

    public virtual VolandemortLoyality? Vl { get; set; }

    public virtual ICollection<WizardAchievment> WizardAchievmentApprovedNavigations { get; set; } = new List<WizardAchievment>();

    public virtual ICollection<WizardAchievment> WizardAchievmentWizards { get; set; } = new List<WizardAchievment>();

    public virtual ICollection<WizardSpell> WizardSpells { get; set; } = new List<WizardSpell>();
}
