using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class Bank
{
    public int BankId { get; set; }

    public string BankName { get; set; } = null!;

    public string? BankLocation { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<UserBank> UserBanks { get; set; } = new List<UserBank>();
}
