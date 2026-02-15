using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.AccountData
{
    public class UserDTO
    {
        public string Message { get; set; } = null!;

        public bool IsRegistered { get; set; }

        public IEnumerable<string>? Errors { get; set; }
    }
}
