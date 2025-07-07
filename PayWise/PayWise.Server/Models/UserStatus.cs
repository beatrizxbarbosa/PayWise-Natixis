using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class UserStatus
{
    public int StatusId { get; set; }

    public string? StatusType { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
