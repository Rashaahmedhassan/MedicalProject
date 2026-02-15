using AutoMapper;
using Medical.Domain.Entities;
using Medical.Application.DTOs.FAQ;

namespace Medical.Application.Mappings
{
    public class FaqProfile : Profile
    {
        public FaqProfile()
        {
            CreateMap<FaqCreateDto, FAQQuestion>();
            CreateMap<FaqUpdateDto, FAQQuestion>();
            CreateMap<FAQQuestion, FaqReadDto>();
        }
    }
}
