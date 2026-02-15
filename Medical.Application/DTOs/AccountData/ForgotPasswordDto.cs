using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.AccountData
{
    public class ForgotPasswordDto
    {
        public string EmailOrPhone { get; set; } = null!;
    }
}
