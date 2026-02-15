using Microsoft.AspNetCore.Http;

namespace Medical.Application.DTOs.UserprofileDtos
{
    public class UpdateUserProfileImageDtos
    {
        public IFormFile? Image { get; set; }
    }
}
