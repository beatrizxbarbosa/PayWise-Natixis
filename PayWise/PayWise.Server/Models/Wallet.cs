using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class Wallet
{
    public int WalletId { get; set; }

    public decimal Balance { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public virtual User? User { get; set; }
}
