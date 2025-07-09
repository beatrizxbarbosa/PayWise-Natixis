using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public enum TransactionType
{
    Deposit = 1,
    Withdrawal = 2,
    Transfer = 3,
    Payment = 4,
    Refund = 5
}
