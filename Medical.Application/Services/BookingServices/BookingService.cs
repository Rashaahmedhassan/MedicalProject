using AutoMapper;
using Medical.Application.DTOs.Bookings;
using Medical.Application.Interfaces.IBookingServices;
using Medical.Application.Interfaces.IPaymentService;
using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Domain.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Medical.Application.Services.BookingServices;

public class BookingService : IBookingService
{
    private readonly IDoctorWorkingHourRepository _workingHourRepository;
    private readonly IDoctorAppointmentRepository _appointmentRepository;
    private readonly IPatientBookingRepository _bookingRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IPaymentService _paymentService;
    private readonly IMapper _mapper;

    public BookingService(
        IDoctorWorkingHourRepository workingHourRepository,
        IDoctorAppointmentRepository appointmentRepository,
        IPatientBookingRepository bookingRepository,
        INotificationRepository notificationRepository,
        IPaymentService paymentService,
        IMapper mapper)
    {
        _workingHourRepository = workingHourRepository;
        _appointmentRepository = appointmentRepository;
        _bookingRepository = bookingRepository;
        _notificationRepository = notificationRepository;
        _paymentService = paymentService;
        _mapper = mapper;
    }

    private static BookingWeekDay MapDateToBookingWeekDay(DateOnly date)
    {
        return date.DayOfWeek switch
        {
            DayOfWeek.Saturday  => BookingWeekDay.Saturday,
            DayOfWeek.Sunday    => BookingWeekDay.Sunday,
            DayOfWeek.Monday    => BookingWeekDay.Monday,
            DayOfWeek.Tuesday   => BookingWeekDay.Tuesday,
            DayOfWeek.Wednesday => BookingWeekDay.Wednesday,
            DayOfWeek.Thursday  => BookingWeekDay.Thursday,
            DayOfWeek.Friday    => BookingWeekDay.Friday,
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public async Task<List<DoctorCalendarDto>> GetDoctorCalendarAsync(int doctorId)
    {
        var doctorExists = await _bookingRepository.DoctorExistsAsync(doctorId);
        if (!doctorExists)
            throw new KeyNotFoundException("Doctor not found");

        var workingHours = await _workingHourRepository
            .GetActiveByDoctorIdAsync(doctorId);

        return _mapper.Map<List<DoctorCalendarDto>>(workingHours);
    }

    public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int doctorId, DateOnly date)
    {
        var doctorExists = await _bookingRepository.DoctorExistsAsync(doctorId);
        if (!doctorExists)
            throw new KeyNotFoundException("Doctor not found");

        var day = MapDateToBookingWeekDay(date);

        var dayAppointments =
            await _appointmentRepository.GetDoctorAppointmentsByDayAsync(doctorId, day);

        var bookedAppointments = await _bookingRepository
            .GetBookedAppointmentsByDateAsync(doctorId, date);

        var bookedIds = bookedAppointments
            .Select(b => b.DoctorAppointmentId)
            .ToList();

        var availableAppointments = dayAppointments
            .Where(a => !bookedIds.Contains(a.Id))
            .ToList();

        return _mapper.Map<List<AvailableSlotDto>>(availableAppointments);
    }


 public async Task<CreateBookingResponse> CreateBookingAsync(
    string userId,
    CreateBookingRequest request)
{
    var exists = await _bookingRepository
        .ExistsAsync(request.AppointmentId, request.BookingDate);

    if (exists)
        throw new InvalidOperationException("Slot already booked");

    var appointment = await _bookingRepository
        .GetAppointmentAsync(request.AppointmentId);

    if (appointment == null)
        throw new KeyNotFoundException("Invalid appointment");

    var price = await _bookingRepository.GetDoctorPriceAsync(appointment.DoctorId);

    var booking = _mapper.Map<PatientBooking>(request);

    booking.PatientId = userId;
    booking.DoctorId = appointment.DoctorId;
    booking.DoctorAppointmentId = appointment.Id;

    booking.Status = BookingStatus.Pending;

    if (request.BookingFor == BookingFor.Self)
    {
        booking.FullName = null;
        booking.Gender = null;
        booking.DateOfBirth = null;
    }

    await _bookingRepository.CreateAsync(booking);
    await _bookingRepository.CommitAsync();

    return new CreateBookingResponse
    {
        BookingId = booking.Id,
        Price = price
    };
}



    public async Task CancelBookingAsync(int bookingId)
    {
        // Load booking without Include(Doctor) to avoid "Data is Null" when DoctorProfile has null columns
        var booking = await _bookingRepository.GetByIdForCancelAsync(bookingId);
        if (booking == null)
            throw new KeyNotFoundException("Booking not found");

        if (booking.Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Booking already cancelled");

        var payment = await _bookingRepository.GetPaymentByBookingIdAsync(bookingId);

        if (payment != null && payment.PaymentStatus == PaymentStatus.Paid &&
            !string.IsNullOrEmpty(payment.TransactionRef))
        {
            await _paymentService.RefundAsync(payment.TransactionRef);
        }

        booking.Status = BookingStatus.Cancelled;
        await _bookingRepository.CommitAsync();

        // Two notifications after cancel: one for patient, one for doctor; type = CancelBooking
        // 1) Patient notification: your booking was cancelled
        var patientNotification = new Notification
        {
            UserId = booking.PatientId,
            Title = "Booking Cancelled",
            Message = $"Your booking scheduled on {booking.BookingDate} has been cancelled.",
            NotificationType = NotificationType.CancelBooking,
            IsRead = false
        };

        // 2) Doctor notification: a booking was cancelled
        var doctorUserId = await _bookingRepository.GetDoctorUserIdByDoctorIdAsync(booking.DoctorId);
        if (!string.IsNullOrEmpty(doctorUserId))
        {
            var doctorNotification = new Notification
            {
                UserId = doctorUserId,
                Title = "Booking Cancelled",
                Message = $"A booking scheduled on {booking.BookingDate} has been cancelled.",
                NotificationType = NotificationType.CancelBooking,
                IsRead = false
            };
            await _notificationRepository.CreateAsync(doctorNotification);
        }

        await _notificationRepository.CreateAsync(patientNotification);

        await _notificationRepository.CommitAsync();
    }
}
