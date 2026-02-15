using Medical.Application.DTOs.Payments;
using Medical.Domain.Enums;

namespace Medical.Application.Interfaces.IPaymentService;

public interface IPaymentService
{
    Task<CreatePaymentIntentResponse> CreatePaymentIntentAsync(CreatePaymentIntentRequest request);
    Task UpdatePaymentStatusAsync(string transactionRef, PaymentStatus status);
    Task RefundAsync(string transactionRef);
}