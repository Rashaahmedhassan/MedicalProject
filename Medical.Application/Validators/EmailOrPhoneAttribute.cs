using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Medical.Application.Validators
{
    public class EmailOrPhoneAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Email or phone is required");

            var input = value.ToString()!;

            var isEmail = new EmailAddressAttribute().IsValid(input);
            var isPhone = Regex.IsMatch(input, @"^\+?[0-9]{10,15}$");

            if (!isEmail && !isPhone)
                return new ValidationResult("Enter a valid email or phone number");

            return ValidationResult.Success;
        }
    }
}
