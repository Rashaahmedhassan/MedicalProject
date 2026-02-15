using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class DoctorReview : BaseEntity
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public string UserId { get; set; } = null!;

    public byte Rating { get; set; }

    public string? Comment { get; set; }


    public virtual DoctorProfile Doctor { get; set; } = null!;

}
