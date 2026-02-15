using Medical.Domain.Entities;

namespace Medical.Domain.IRepositories;

public interface IDoctorWorkingHourRepository
{
    Task<List<DoctorWorkingHour>> GetActiveByDoctorIdAsync(int doctorId);

}