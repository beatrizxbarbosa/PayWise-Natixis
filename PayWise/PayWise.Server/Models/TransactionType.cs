using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class TransactionType
{
    public int TransactionTypeId { get; set; }

    public string? TransactionType1 { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
