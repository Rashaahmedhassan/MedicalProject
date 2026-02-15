namespace Medical.Application.DTOs.Bookings;

public class AvailableSlotDto
{
    public int AppointmentId { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}