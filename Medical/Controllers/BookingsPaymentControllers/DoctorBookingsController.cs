using System.Security.Claims;
using Medical.Application.Common;
using Medical.Application.DTOs.Bookings;
using Medical.Application.Interfaces.IBookingServices;
using Medical.Controllers.Base;
using Medical.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Medical.Controllers.BookingsPaymentControllers;

[Authorize]
[Route("api/[controller]")]
public class DoctorBookingsController : AppBaseController
{
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public DoctorBookingsController(
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager)
    {
        _bookingService = bookingService;
        _userManager = userManager;
    }

    [HttpGet("{doctorId}/calendar")]
    public async Task<IActionResult> GetDoctorCalendar(int doctorId)
    {
        var result = await _bookingService.GetDoctorCalendarAsync(doctorId);
        return ApiResponse(ResponseHandler.Success(result));
    }

    [HttpGet("{doctorId}/available-slots")]
    public async Task<IActionResult> GetAvailableSlots(
        int doctorId,
        [FromQuery] DateOnly date)
    {
        var result = await _bookingService.GetAvailableSlotsAsync(doctorId, date);
        return ApiResponse(ResponseHandler.Success(result));
    }

    [HttpPost("create-booking")]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequest? request)
    {
        if (request == null)
            return ApiResponse(ResponseHandler.Fail<object>("Request body is required", 400));

        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email))
            return ApiResponse(ResponseHandler.Unauthorized<object>("User not authenticated"));

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return ApiResponse(ResponseHandler.NotFound<object>("User not found"));

        var result = await _bookingService.CreateBookingAsync(user.Id, request);

        return ApiResponse(ResponseHandler.Created(result, "Booking created"));
    }

    [HttpPost("cancel-booking/{bookingId}")]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        await _bookingService.CancelBookingAsync(bookingId);
        return ApiResponse(ResponseHandler.Success<object>(null, "Booking cancelled"));
    }
}
