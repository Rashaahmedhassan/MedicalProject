
using Medical.Domain.Entities;
using Medical.Domain.IRepositories;
using Medical.Infrastructure.Data;
namespace Medical.Infrastructure.Generic
{
    public class UserProfileRepostiory : GenericRepository<UserProfile>, IUserProfileRepository
    {
        private readonly MedicalDbContext _context;

        public UserProfileRepostiory(MedicalDbContext context) : base(context)
        {
            _context = context;
        }
        
       
    }
}
