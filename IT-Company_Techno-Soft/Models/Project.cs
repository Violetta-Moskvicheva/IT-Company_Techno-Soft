using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft.Models;

public partial class Project
{
    public int Id { get; set; }

    public string NameProject { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int IdStatusProjectName { get; set; }

    public int IdManagerProject { get; set; }

    public string Image { get; set; } = null!;

    public DateOnly DateStart { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual StatusesProject StatusesProject { get; set; } = null!;

    public virtual ICollection<ProjectAssignment> ProjectAssignments { get; set; } = new List<ProjectAssignment>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
