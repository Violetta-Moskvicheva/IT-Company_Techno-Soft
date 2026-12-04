using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft;

public partial class ProjectAssignment
{
    public int Id { get; set; }

    public int IdProject { get; set; }

    public int IdEmployee { get; set; }

    public int IdRoleInProject { get; set; }

    public virtual User IdEmployeeNavigation { get; set; } = null!;

    public virtual Project IdProjectNavigation { get; set; } = null!;

    public virtual RoleInProject IdRoleInProjectNavigation { get; set; } = null!;
}
