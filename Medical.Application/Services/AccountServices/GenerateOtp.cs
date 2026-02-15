using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.Services.AccountServices
{
    public static class GenerateOtp
    {
        public static string GenerateOtpCode()
        {
            return RandomNumberGenerator
                  .GetInt32(100000, 999999)
                  .ToString();
        }
    }
}
