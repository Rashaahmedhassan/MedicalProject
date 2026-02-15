using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Entities;

namespace Medical.Domain.Entities;

public class DoctorProfile : BaseEntity
{
    public int Id { get; set; }

    public string? UserId { get; set; } = null!;
    public int? SpecialtyId { get; set; }
    public string Specialization { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    

    public string Bio { get; set; } = null!;

    public decimal? Price { get; set; }

    public string ClinicName { get; set; } = null!;

    public string? ProfileImage { get; set; }

    public bool IsActive { get; set; }

    public int? CityId { get; set; }

    public int? TotalReviews { get; set; }

    public decimal? AverageRating { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public int? YearsOfExperience { get; set; }

    public virtual ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();

    public virtual City? City { get; set; }

    public virtual ICollection<DoctorAppointment> DoctorAppointments { get; set; } = new List<DoctorAppointment>();

    public virtual ICollection<DoctorReview> DoctorReviews { get; set; } = new List<DoctorReview>();

    public virtual ICollection<DoctorWorkingHour> DoctorWorkingHours { get; set; } = new List<DoctorWorkingHour>();

    public virtual ICollection<PatientBooking> PatientBookings { get; set; } = new List<PatientBooking>();

    public virtual ICollection<PatientFavoriteDoctor> PatientFavoriteDoctors { get; set; } = new List<PatientFavoriteDoctor>();

    public virtual MedicalSpecialty Specialty { get; set; } = null!;

}
