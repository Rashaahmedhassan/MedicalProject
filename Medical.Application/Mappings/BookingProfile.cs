using AutoMapper;
using Medical.Application.DTOs.Bookings;
using Medical.Application.DTOs.Payments;
using Medical.Domain.Entities;
using Medical.Domain.Enums;

namespace Medical.Application.Mappings;

public class BookingProfile : Profile
{
    public BookingProfile()
    {
        CreateMap<DoctorWorkingHour, DoctorCalendarDto>()
            .ForMember(dest => dest.Day,
                opt => opt.MapFrom(src => (int)src.DayOfWeek))
            .ForMember(dest => dest.DayName,
                opt => opt.MapFrom(src => src.DayOfWeek.ToString()));

        CreateMap<DoctorAppointment, AvailableSlotDto>()
            .ForMember(dest => dest.AppointmentId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.StartTime,
                opt => opt.MapFrom(src => src.StartTime))
            .ForMember(dest => dest.EndTime,
                opt => opt.MapFrom(src => src.EndTime));

        CreateMap<CreateBookingRequest, PatientBooking>()
            .ForMember(dest => dest.PatientId, opt => opt.Ignore());

        CreateMap<PatientBooking, CreateBookingResponse>()
            .ForMember(dest => dest.BookingId,
                opt => opt.MapFrom(src => src.Id));

        CreateMap<CreatePaymentIntentRequest, Payment>()
            .ForMember(dest => dest.TotalAmount,
                opt => opt.MapFrom(src => src.Amount))
            .ForMember(dest => dest.PaymentStatus,
                opt => opt.MapFrom(src => PaymentStatus.Pending));

        CreateMap<Payment, CreatePaymentIntentResponse>()
            .ForMember(dest => dest.PaymentId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.ClientSecret,
                opt => opt.Ignore());
    }
}