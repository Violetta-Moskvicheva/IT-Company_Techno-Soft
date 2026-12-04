using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft;

public partial class StatusesTask
{
    public int Id { get; set; }

    public string StatusTaskName { get; set; } = null!;

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
