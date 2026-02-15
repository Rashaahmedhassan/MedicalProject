using Medical.Domain.Entities;
namespace Medical.Domain.IRepositories
{
    public interface IPatientBokingRepostiory:IGenericRepository<PatientBooking>
    {
        Task<int> GetCountToDoctors(string patientId);
    }
}
