using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer,
    Payment,
    Refund
}
