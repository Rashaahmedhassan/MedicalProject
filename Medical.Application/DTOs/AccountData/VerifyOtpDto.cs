using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.AccountData
{
    public class VerifyOtpDto
    {
        public string EmailOrPhone { get; set; } = null!;
        public string Otp { get; set; } = null!;
    }
}
