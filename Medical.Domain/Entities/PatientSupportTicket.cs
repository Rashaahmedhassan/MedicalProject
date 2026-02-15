using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public  class PatientSupportTicket : BaseEntity
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string Description { get; set; } = null!;


}
