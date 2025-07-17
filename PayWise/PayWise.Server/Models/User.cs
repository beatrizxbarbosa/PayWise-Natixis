using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = string.Empty;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public UserRole UserRole { get; set; }

    public UserStatus UserStatus { get; set; }

    public virtual ICollection<UserBank> UserBanks { get; set; } = new List<UserBank>();

    public virtual ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public string? Nif { get; set; } = null!;
}
