using System;
using System.Collections.Generic;
using Medical.Domain.Common;
using Medical.Domain.Enums;

namespace Medical.Domain.Entities;

public  class Payment : BaseEntity
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public decimal TotalAmount { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public string? TransactionRef { get; set; }


    public virtual PatientBooking Booking { get; set; } = null!;
}
