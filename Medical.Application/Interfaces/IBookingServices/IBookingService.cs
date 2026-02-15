using Medical.Application.Common;
using Medical.Application.DTOs.Bookings;

namespace Medical.Application.Interfaces.IBookingServices;

public interface IBookingService
{
    Task<List<DoctorCalendarDto>> GetDoctorCalendarAsync(int doctorId);
    Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int doctorId, DateOnly date);
    Task<CreateBookingResponse> CreateBookingAsync(string userId, CreateBookingRequest request);
    Task CancelBookingAsync(int bookingId);

}