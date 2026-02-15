using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;

namespace Medical.Infrastructure.Generic
{
    public class LanguageRepository : GenericRepository<Language>, ILanguageRePository
    {
        public LanguageRepository(MedicalDbContext context) : base(context)
        {
        }
    }
}
