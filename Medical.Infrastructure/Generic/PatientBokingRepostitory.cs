using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;


namespace Medical.Infrastructure.Generic
{
    public class PatientBokingRepostitory : GenericRepository<PatientBooking>, IPatientBokingRepostiory
    {
        private readonly MedicalDbContext context;

        public PatientBokingRepostitory(MedicalDbContext context) : base(context)
        {
            this.context = context;
        }
        public async Task<int> GetCountToDoctors(string patientId)
        {
            return await context.PatientBookings.Where(e => e.PatientId == patientId)
                .Select(e => e.DoctorId).Distinct().CountAsync();
            
        }
    }
}
