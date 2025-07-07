using System;
using System.Collections.Generic;

namespace PayWise.Server.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public string NotificationMessage { get; set; } = null!;

    public DateOnly NotificationDate { get; set; }

    public bool NotificationStatus { get; set; }

    public int? NotificationTypeId { get; set; }

    public int? UserId { get; set; }

    public virtual NotificationType? NotificationType { get; set; }

    public virtual User? User { get; set; }
}
