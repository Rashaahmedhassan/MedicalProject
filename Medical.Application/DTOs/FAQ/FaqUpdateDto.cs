using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.FAQ
{
    public class FaqUpdateDto: BaseFAQDto
    {
        public bool IsActive { get; set; }
    }
}
