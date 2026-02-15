using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public  class PatientFavoriteDoctor : BaseEntity
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public int DoctorId { get; set; }


    public virtual DoctorProfile Doctor { get; set; } = null!;

}
