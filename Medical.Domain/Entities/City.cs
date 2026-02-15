using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class City : BaseEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string ShortTitle { get; set; } = null!;

    public bool IsActive { get; set; }
    

    public virtual ICollection<DoctorProfile> DoctorProfiles { get; set; } = new List<DoctorProfile>();
}
