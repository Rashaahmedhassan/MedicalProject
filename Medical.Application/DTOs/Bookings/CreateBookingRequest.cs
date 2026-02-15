using Medical.Domain.Enums;

namespace Medical.Application.DTOs.Bookings;

public class CreateBookingRequest
{
    public int DoctorId { get; set; }

    public int AppointmentId { get; set; }
    public DateOnly BookingDate { get; set; }

    public BookingFor BookingFor { get; set; }

    public string? FullName { get; set; }
    public BookingGender? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }

    public string? ReasonForVisit { get; set; }
}