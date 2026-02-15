using Medical.Domain.Entities;
using Microsoft.AspNetCore.Identity;


namespace Medical.Domain.Identity
{
    public class ApplicationUser :IdentityUser
    {
        public virtual UserProfile? UserProfile { get; set; } 
    }
}
