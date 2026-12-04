using System;
using System.Collections.Generic;

namespace IT_Company_Techno_Soft.Models;

public partial class JobTitle
{
    public int Id { get; set; }

    public string JobTitleName { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
