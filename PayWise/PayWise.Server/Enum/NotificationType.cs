using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public enum NotificationType
{
    Fraud = 1,
    Transaction = 2,
    LowBalance = 3,
    ExtremeBalance = 4
}
