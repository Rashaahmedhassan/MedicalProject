using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class MedicalSpecialty : BaseEntity
{
    public int Id { get; set; }

    public string? Title { get; set; }
    

    public virtual ICollection<DoctorProfile> DoctorProfiles { get; set; } = new List<DoctorProfile>();
}
