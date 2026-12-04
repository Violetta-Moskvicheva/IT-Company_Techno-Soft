using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft.Models;

public partial class ProjectAssignment
{
    public int Id { get; set; }

    public int IdProject { get; set; }

    public int IdEmployee { get; set; }

    public int IdRoleInProject { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual RoleInProject RoleInProject { get; set; } = null!;
}
