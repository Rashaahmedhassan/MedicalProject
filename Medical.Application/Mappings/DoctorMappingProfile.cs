using AutoMapper;
using Medical.Application.DTOs.Admin.Doctor;
using Medical.Domain.Entities;
using System.Numerics;

namespace Medical.Application.Mappings
{
    public class DoctorMappingProfile : Profile
    {
        public DoctorMappingProfile()
        {
            CreateMap<CreateDoctorDto, DoctorProfile>();

            CreateMap<UpdateDoctorDto, DoctorProfile>();

            CreateMap<DoctorProfile, GetDoctorDto>();
        }
    }

}
