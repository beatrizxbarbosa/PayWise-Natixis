using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public int? WalletId { get; set; }

    public int? TransactionTypeId { get; set; }

    public virtual TransactionType? TransactionType { get; set; }

    public virtual Wallet? Wallet { get; set; }
}
