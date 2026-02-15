using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Enums;


namespace Medical.Domain.Entities;

public class DoctorWorkingHour : BaseEntity
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public bool? IsActive { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
    

    public BookingWeekDay DayOfWeek { get; set; }

    public virtual DoctorProfile Doctor { get; set; } = null!;

    public virtual ICollection<DoctorAppointment> DoctorAppointments { get; set; } = new List<DoctorAppointment>();
}
