namespace Medical.Application.DTOs.Bookings;

public class DoctorCalendarDto
{
    public int Day { get; set; }
    public string DayName { get; set; } = null!;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}