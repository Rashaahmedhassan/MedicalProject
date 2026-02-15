using Medical.Domain.Entities;

namespace Medical.Domain.IRepositories;

public interface IPatientBookingRepository
{
    Task CreateAsync(PatientBooking booking);

    Task<bool> ExistsAsync(int appointmentId, DateOnly date);

    Task<DoctorAppointment?> GetAppointmentAsync(int appointmentId);

    Task<decimal> GetDoctorPriceAsync(int doctorId);

    Task<PatientBooking?> GetByIdAsync(int bookingId);

    /// <summary>Gets booking by id without loading Doctor/DoctorAppointment (avoids null materialization).</summary>
    Task<PatientBooking?> GetByIdForCancelAsync(int bookingId);

    Task<string?> GetDoctorUserIdByDoctorIdAsync(int doctorId);

    Task<Payment?> GetPaymentByBookingIdAsync(int bookingId);

    Task<bool> DoctorExistsAsync(int doctorId);

    Task<bool> CommitAsync();
    Task<List<PatientBooking>> GetBookedAppointmentsByDateAsync(int doctorId, DateOnly date);

}