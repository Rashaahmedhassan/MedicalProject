using Medical.Application.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.AccountData
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Email or phone number is required")]
        [MaxLength(50, ErrorMessage = "Maximum length is 50 characters")]
        [EmailOrPhone]
        public string EmailOrPhone { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z]).+$",
            ErrorMessage = "Password must contain at least one uppercase and one lowercase letter"
        )]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
