using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Repositories;

public class PatientBookingRepository : IPatientBookingRepository
{
    private readonly MedicalDbContext _context;

    public PatientBookingRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(PatientBooking booking)
    {
        await _context.PatientBookings.AddAsync(booking);
    }

    public async Task<bool> ExistsAsync(int appointmentId, DateOnly date)
    {
        return await _context.PatientBookings.AnyAsync(x =>
            x.DoctorAppointmentId == appointmentId &&
            x.BookingDate == date &&
            (x.Status == BookingStatus.Confirmed ||
             x.Status == BookingStatus.Completed));
    }

    public async Task<DoctorAppointment?> GetAppointmentAsync(int appointmentId)
    {
        return await _context.DoctorAppointments
            .FirstOrDefaultAsync(x => x.Id == appointmentId && x.IsActive);
    }

    public async Task<decimal> GetDoctorPriceAsync(int doctorId)
    {
        var price = await _context.DoctorProfiles
            .Where(x => x.Id == doctorId)
            .Select(x => x.Price)
            .FirstOrDefaultAsync();
        return price ?? 0;
    }

    public async Task<PatientBooking?> GetByIdAsync(int bookingId)
    {
        return await _context.PatientBookings
            .Include(x => x.Doctor)
            .Include(x => x.DoctorAppointment)
            .FirstOrDefaultAsync(x => x.Id == bookingId);
    }

    public async Task<PatientBooking?> GetByIdForCancelAsync(int bookingId)
    {
        return await _context.PatientBookings
            .FirstOrDefaultAsync(x => x.Id == bookingId);
    }

    public async Task<string?> GetDoctorUserIdByDoctorIdAsync(int doctorId)
    {
        return await _context.DoctorProfiles
            .Where(x => x.Id == doctorId)
            .Select(x => x.UserId)
            .FirstOrDefaultAsync();
    }

    public async Task<Payment?> GetPaymentByBookingIdAsync(int bookingId)
    {
        return await _context.Payments
            .FirstOrDefaultAsync(x => x.BookingId == bookingId);
    }

    public async Task<bool> DoctorExistsAsync(int doctorId)
    {
        return await _context.DoctorProfiles
            .AnyAsync(x => x.Id == doctorId && x.IsActive);
    }

    public async Task<List<PatientBooking>> GetBookedAppointmentsByDateAsync(int doctorId, DateOnly date)
    {
        return await _context.PatientBookings
            .Where(x =>
                x.DoctorId == doctorId &&
                x.BookingDate == date &&
                (x.Status == BookingStatus.Confirmed ||
                 x.Status == BookingStatus.Completed))
            .ToListAsync();
    }

    public async Task<bool> CommitAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}
