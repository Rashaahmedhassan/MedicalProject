namespace Medical.Application.DTOs.Payments;

public class CreatePaymentIntentRequest
{
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
}