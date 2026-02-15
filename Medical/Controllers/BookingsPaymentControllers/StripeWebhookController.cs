using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using Medical.Infrastructure.Data;
using Medical.Infrastructure.Options.Payment;
using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Medical.Controllers.BookingsPaymentControllers;

[ApiController]
[Route("api/stripe/webhook")]
public class StripeWebhookController : ControllerBase
{
    private readonly MedicalDbContext _context;
    private readonly ILogger<StripeWebhookController> _logger;
    private readonly string _webhookSecret;

    public StripeWebhookController(
        MedicalDbContext context,
        ILogger<StripeWebhookController> logger,
        IOptions<StripeSettings> stripeSettings)
    {
        _context = context;
        _logger = logger;
        _webhookSecret = stripeSettings.Value.WebhookSecret;
    }

    [HttpPost]
    public async Task<IActionResult> Handle()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var stripeSignature = Request.Headers["Stripe-Signature"].ToString();

        if (string.IsNullOrEmpty(_webhookSecret))
        {
            _logger.LogWarning("Stripe WebhookSecret is not configured. Set StripeSettings:WebhookSecret in appsettings.");
        }

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(json, stripeSignature, _webhookSecret);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Stripe webhook signature verification failed");
            return BadRequest();
        }

        if (stripeEvent.Type != "checkout.session.completed")
            return Ok();

        var session = stripeEvent.Data.Object as Session;
        if (session == null || session.PaymentStatus != "paid")
        {
            _logger.LogWarning("checkout.session.completed ignored: session null or PaymentStatus not paid");
            return Ok();
        }

        if (!session.Metadata.TryGetValue("paymentId", out var paymentIdStr) || string.IsNullOrEmpty(paymentIdStr))
        {
            _logger.LogWarning("Stripe session metadata missing paymentId");
            return Ok();
        }

        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id.ToString() == paymentIdStr);

        if (payment == null)
        {
            _logger.LogWarning("Payment not found for paymentId={PaymentId}", paymentIdStr);
            return Ok();
        }

        payment.PaymentStatus = PaymentStatus.Paid;

        // بعد اكتمال الدفع يصبح PaymentIntentId متوفراً؛ نحفظه في TransactionRef للاسترداد لاحقاً
        if (!string.IsNullOrEmpty(session.PaymentIntentId))
            payment.TransactionRef = session.PaymentIntentId;

        var booking = await _context.PatientBookings
            .FirstOrDefaultAsync(b => b.Id == payment.BookingId);

        if (booking != null)
        {
            booking.Status = BookingStatus.Confirmed;
            _logger.LogInformation("Booking {BookingId} status updated to Confirmed (payment {PaymentId} paid)", booking.Id, payment.Id);

            // Two notifications after successful payment: one for patient, one for doctor; type = Booking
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
                    Title = "Booking Confirmed",
                    Message = $"A new booking scheduled on {booking.BookingDate} has been confirmed.",
                    NotificationType = NotificationType.Booking,
                    IsRead = false
                };
                _context.Notifications.Add(doctorNotification);
            }
        }
        else
        {
            _logger.LogWarning("Booking not found for BookingId={BookingId}", payment.BookingId);
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Payment {PaymentId} status updated to Paid", payment.Id);

        return Ok();
    }
}
