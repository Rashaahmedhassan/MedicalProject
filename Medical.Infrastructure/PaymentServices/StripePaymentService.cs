using AutoMapper;
using Medical.Application.DTOs.Payments;
using Medical.Application.Interfaces.IPaymentService;
using Medical.Domain.Entities;
using Medical.Domain.Enums;
using Medical.Infrastructure.Data;
using Medical.Infrastructure.Options.Payment;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Medical.Infrastructure.PaymentServices
{
    public class StripePaymentService : IPaymentService
    {
        private readonly MedicalDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StripePaymentService(
            IOptions<StripeSettings> settings,
            MedicalDbContext context,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            StripeConfiguration.ApiKey = settings.Value.SecretKey;
            _context = context;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CreatePaymentIntentResponse> CreatePaymentIntentAsync(CreatePaymentIntentRequest request)
        {
            try
            {
                var payment = _mapper.Map<Payment>(request);
                payment.PaymentStatus = PaymentStatus.Pending;

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // نبني BaseUrl ديناميك من الـ HttpContext (scheme + host + port)
                var httpContext = _httpContextAccessor.HttpContext;
                var baseUrl = httpContext != null
                    ? $"{httpContext.Request.Scheme}://{httpContext.Request.Host}"
                    : "https://yourdomain.com";

                var options = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmount = (long)(request.Amount * 100),
                                Currency = "egp",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = "Booking Payment",
                                },
                            },
                            Quantity = 1,
                        },
                    },
                    Mode = "payment",
                    SuccessUrl = $"{baseUrl}/api/payments/success?session_id={{CHECKOUT_SESSION_ID}}",
                    CancelUrl = $"{baseUrl}/api/payments/cancel",
                    Metadata = new Dictionary<string, string>
                    {
                        { "paymentId", payment.Id.ToString() },
                        { "bookingId", payment.BookingId.ToString() }
                    }
                };

                var sessionService = new SessionService();
                var session = await sessionService.CreateAsync(options);

                  payment.TransactionRef = session.Id;
                await _context.SaveChangesAsync();

                var response = _mapper.Map<CreatePaymentIntentResponse>(payment);
                response.ClientSecret = session.Id; 
                response.CheckoutUrl = session.Url;

                return response;
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException != null ? ex.InnerException.ToString() : "";
                throw new Exception($"StripePaymentService Error: {ex.Message} | Inner: {inner}");
            }
        }

        public async Task UpdatePaymentStatusAsync(string transactionRef, PaymentStatus status)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.TransactionRef == transactionRef);

            if (payment == null)
                throw new Exception("Payment not found");

            payment.PaymentStatus = status;
            await _context.SaveChangesAsync();
        }

        public async Task RefundAsync(string transactionRef)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.TransactionRef == transactionRef);

            if (payment == null)
                throw new Exception("Payment not found");

            if (payment.PaymentStatus != PaymentStatus.Paid)
                throw new Exception("Only paid payments can be refunded");

            var refundService = new RefundService();

            await refundService.CreateAsync(new RefundCreateOptions
            {
                PaymentIntent = transactionRef
            });

            payment.PaymentStatus = PaymentStatus.Refunded;
            await _context.SaveChangesAsync();
        }
    }
}
