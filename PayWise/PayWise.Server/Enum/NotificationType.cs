using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public enum NotificationType
{
    Fraud,
    Transaction,
    LowBalance,
    ExtremeBalance
}
