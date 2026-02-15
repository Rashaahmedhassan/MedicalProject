using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical.Application.DTOs.Admin.Doctor
{
    public class BaseDoctorDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Specialization { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

       // public List<DoctorScheduleDto> Schedules { get; set; } = new();
    }
}
