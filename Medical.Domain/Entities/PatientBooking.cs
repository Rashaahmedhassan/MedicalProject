using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Enums;

namespace Medical.Domain.Entities;

public class PatientBooking : BaseEntity
{
    public int Id { get; set; }

    public string PatientId { get; set; } = null!;

    public int DoctorId { get; set; }

    public int DoctorAppointmentId { get; set; }

    public BookingFor BookingFor { get; set; }

    public string? FullName { get; set; }

     public BookingGender? Gender { get; set; }


    public DateOnly? DateOfBirth { get; set; }

    public string? ReasonForVisit { get; set; }

    public BookingStatus Status { get; set; }



    public DateOnly? BookingDate { get; set; }

    public virtual DoctorProfile Doctor { get; set; } = null!;

    public virtual DoctorAppointment DoctorAppointment { get; set; } = null!;
    
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
