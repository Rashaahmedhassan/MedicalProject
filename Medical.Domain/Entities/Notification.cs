using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Enums;

namespace Medical.Domain.Entities;

public class Notification : BaseEntity
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public NotificationType NotificationType { get; set; }

    public bool IsRead { get; set; } = false;


}
