using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft.Models;

public partial class Task
{
    public int Id { get; set; }

    public string NameTask { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int IdStatusTaskName { get; set; }

    public int IdPriority { get; set; }

    public int IdProject { get; set; }

    public int IdExecuter { get; set; }

    public DateOnly DateCreated { get; set; }

    public DateOnly DateExecute { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Priority Priority { get; set; } = null!;

    public virtual Project Project { get; set; } = null!;

    public virtual StatusesTask StatusesTask { get; set; } = null!;
}
