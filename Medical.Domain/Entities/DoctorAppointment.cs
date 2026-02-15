using System;
using System.Collections.Generic;
using Medical.Domain.Common;

namespace Medical.Domain.Entities;

public class DoctorAppointment : BaseEntity
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool IsActive { get; set; }


    public int? WorkingHourId { get; set; }

    public virtual DoctorProfile Doctor { get; set; } = null!;

    public virtual ICollection<PatientBooking> PatientBookings { get; set; } = new List<PatientBooking>();

    public virtual DoctorWorkingHour? WorkingHour { get; set; }
}
