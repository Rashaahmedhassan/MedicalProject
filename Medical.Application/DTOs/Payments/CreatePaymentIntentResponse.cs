﻿namespace Medical.Application.DTOs.Payments;

public class CreatePaymentIntentResponse
{
    public string ClientSecret { get; set; } = null!;
    public int PaymentId { get; set; }
    public string? CheckoutUrl { get; set; } 
}