using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class UserBank
{
    public int UserId { get; set; }

    public int BankId { get; set; }

    public DateOnly? CreationDate { get; set; }

    public bool? IsMainAccount { get; set; }

    public virtual Bank Bank { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
