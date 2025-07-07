using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = null!;

    public int? StatusId { get; set; }

    public int? RoleId { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual UserRole? Role { get; set; }

    public virtual UserStatus? Status { get; set; }

    public virtual ICollection<UserBank> UserBanks { get; set; } = new List<UserBank>();

    public virtual ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
}
