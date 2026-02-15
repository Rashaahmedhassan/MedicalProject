using Medical.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Domain.ITokenServices
{
    public interface ITokenService
    {
        Task<string> CreateTokenAsync(ApplicationUser user,UserManager<ApplicationUser> userManager);
    }
}
