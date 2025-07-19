using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public decimal Amount { get; set; }

    public int SenderWalletId { get; set; }
    public int? RecipientWalletId { get; set; }

    public TransactionType TransactionType { get; set; }

    public virtual Wallet SenderWallet { get; set; } = null!;

    public virtual Wallet? RecipientWallet { get; set; }
}