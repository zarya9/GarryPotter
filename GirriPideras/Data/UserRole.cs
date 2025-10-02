using System;
using System.Collections.Generic;

namespace GirriPideras.Data;

public partial class UserRole
{
    public int IdUserRole { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
