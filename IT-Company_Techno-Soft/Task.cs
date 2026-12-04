using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft;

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

    public virtual User IdExecuterNavigation { get; set; } = null!;

    public virtual Priority IdPriorityNavigation { get; set; } = null!;

    public virtual Project IdProjectNavigation { get; set; } = null!;

    public virtual StatusesTask IdStatusTaskNameNavigation { get; set; } = null!;
}
