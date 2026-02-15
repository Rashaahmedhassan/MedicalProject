using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Repositories;

public class DoctorAppointmentRepository : IDoctorAppointmentRepository
{
    private readonly MedicalDbContext _context;

    public DoctorAppointmentRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoctorAppointment>> GetDoctorAppointmentsByDayAsync(
        int doctorId,
        BookingWeekDay day)
    {
        return await _context.DoctorAppointments
            .AsNoTracking()
            .Include(x => x.PatientBookings)
            .Include(x => x.WorkingHour)
            .Where(x =>
                x.DoctorId == doctorId &&
                x.IsActive &&
                x.WorkingHour != null &&
                x.WorkingHour.DayOfWeek == day
            )
            .OrderBy(x => x.StartTime)
            .ToListAsync();
    }
}