using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.Admin.Doctor
{
    public class GetDoctorDto:BaseDoctorDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
}
