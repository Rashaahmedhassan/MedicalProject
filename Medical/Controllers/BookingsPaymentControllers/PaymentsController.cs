using Medical.Application.Common;
using Medical.Application.DTOs.Payments;
using Medical.Application.Interfaces.IPaymentService;
using Medical.Controllers.Base;
using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe.Checkout;

namespace Medical.Controllers.BookingsPaymentControllers;
[Authorize]

[Route("api/[controller]")]
public class PaymentsController : AppBaseController
{
    private readonly IPaymentService _paymentService;
    private readonly MedicalDbContext _context;

    public PaymentsController(
        IPaymentService paymentService,
        MedicalDbContext context)
    {
        _paymentService = paymentService;
        _context = context;
    }

    [HttpPost("create-intent")]
    public async Task<IActionResult> CreatePaymentIntent([FromBody] CreatePaymentIntentRequest request)
    {
        if (!ModelState.IsValid)
            return ApiResponse(ResponseHandler.ValidationFail<object>(
                ModelState.Values.SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage).ToList()
            ));

        try
        {
            var result = await _paymentService.CreatePaymentIntentAsync(request);
            return ApiResponse(ResponseHandler.Success(result, "Payment intent created"));
        }
        catch (Exception ex)
        {
            return ApiResponse(ResponseHandler.ServerError<object>(ex.Message));
        }
    }

 
    [AllowAnonymous]
    [HttpGet("success")]
    public async Task<IActionResult> Success([FromQuery(Name = "session_id")] string sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return BadRequest("Missing session_id");

        var sessionService = new SessionService();
        var session = await sessionService.GetAsync(sessionId);

        if (session == null || session.PaymentStatus != "paid")
            return BadRequest("Payment not completed");

        if (!session.Metadata.TryGetValue("paymentId", out var paymentIdStr) ||
            string.IsNullOrEmpty(paymentIdStr))
        {
            return BadRequest("Payment metadata missing");
        }

        if (!int.TryParse(paymentIdStr, out var paymentId))
            return BadRequest("Invalid paymentId");

        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null)
            return NotFound("Payment not found");

        payment.PaymentStatus = PaymentStatus.Paid;

        if (!string.IsNullOrEmpty(session.PaymentIntentId))
            payment.TransactionRef = session.PaymentIntentId;

        var booking = await _context.PatientBookings
            .FirstOrDefaultAsync(b => b.Id == payment.BookingId);

        if (booking != null)
        {
            booking.Status = BookingStatus.Confirmed;

            var patientNotification = new Notification
            {
                UserId = booking.PatientId,
                Title = "Booking Confirmed",
                Message = $"Your booking scheduled on {booking.BookingDate} has been confirmed.",
                NotificationType = NotificationType.Booking,
                IsRead = false
            };
            _context.Notifications.Add(patientNotification);

            var doctorUserId = await _context.DoctorProfiles
                .Where(x => x.Id == booking.DoctorId)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(doctorUserId))
            {
                var doctorNotification = new Notification
                {
                    UserId = doctorUserId,
                    Title = "New Booking Confirmed",
                    Message = $"A new booking scheduled on {booking.BookingDate} has been confirmed.",
                    NotificationType = NotificationType.Booking,
                    IsRead = false
                };
                _context.Notifications.Add(doctorNotification);
            }
        }

        await _context.SaveChangesAsync();

        return Ok("Payment confirmed and booking updated.");
    }

    [AllowAnonymous]
    [HttpGet("cancel")]
    public IActionResult Cancel()
    {
        return BadRequest("Payment was cancelled.");
    }
}