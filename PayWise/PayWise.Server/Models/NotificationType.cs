using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class NotificationType
{
    public int NotificationTypeId { get; set; }

    public string NotificationType1 { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
