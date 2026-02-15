using Medical.Domain.Entities;
using Medical.Domain.Enums;

namespace Medical.Domain.IRepositories;

public interface IDoctorAppointmentRepository
{
    Task<List<DoctorAppointment>> GetDoctorAppointmentsByDayAsync(
        int doctorId,
        BookingWeekDay day);}