using Mapster;
using Medical.Application.DTOs.UserprofileDtos;
using Medical.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;


namespace Medical.Application.Mappings.Mapster
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfig(this IServiceCollection services)
        {
            TypeAdapterConfig<UserProfile, GetUserProfileDtos>
                .NewConfig()
                .Map(e => e.PhoneNumber, e => e.ApplicationUser.PhoneNumber)
                .Map(e=>e.Email, e => e.ApplicationUser.Email)
                .TwoWays();
           
        }
    }
}
