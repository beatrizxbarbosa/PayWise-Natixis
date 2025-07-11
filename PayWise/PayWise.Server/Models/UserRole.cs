using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class UserRole
{
    public int RoleId { get; set; }

    public string? RoleType { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
