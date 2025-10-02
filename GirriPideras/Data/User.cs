using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class User
{
    public int IdUser { get; set; }

    public string? Username { get; set; }

    public int RoleId { get; set; }

    public DateOnly? CreatedAt { get; set; }

    public virtual ICollection<Login> Logins { get; set; } = new List<Login>();

    public virtual UserRole Role { get; set; } = null!;

    public virtual ICollection<Wizard> Wizards { get; set; } = new List<Wizard>();
}
