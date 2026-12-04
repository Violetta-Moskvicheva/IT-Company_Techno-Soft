using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft.Models;

public partial class RoleInProject
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();
}
