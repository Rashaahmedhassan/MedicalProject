using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Medical.Infrastructure.Repositories;

public class DoctorWorkingHourRepository : IDoctorWorkingHourRepository
{
    private readonly MedicalDbContext _context;

    public DoctorWorkingHourRepository(MedicalDbContext context)
    {
        _context = context;
    }

    public async Task<List<DoctorWorkingHour>> GetActiveByDoctorIdAsync(int doctorId)
    {
        return await _context.DoctorWorkingHours
            .Where(x => x.DoctorId == doctorId && x.IsActive == true)
            .OrderBy(x => x.DayOfWeek)
            .ToListAsync();
    }
}