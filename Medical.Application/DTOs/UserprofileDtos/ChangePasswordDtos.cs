
using System.ComponentModel.DataAnnotations;


namespace Medical.Application.DTOs.UserprofileDtos
{
    public class ChangePasswordDtos
    {
        [Required]
        public string CurrentPassword { get; set; }=string.Empty;
        [Required]
        public string NewPassword {  get; set; }=string.Empty;
    }
}
