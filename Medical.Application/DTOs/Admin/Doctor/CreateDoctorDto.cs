using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Medical.Application.DTOs.Admin.Doctor
{
    public class CreateDoctorDto : BaseDoctorDto
    {
        public string ClinicName { get; set; } = null!;
        public string? ProfileImage { get; set; }
        public string? UserId { get; set; } = null!;
        public int? SpecialtyId { get; set; }
    }

}
