using System;

namespace MiniOrderProcessingApi.Models;

public class PaymentResult
{
    public Guid OrderId { get; set; }
    public string Status { get; set; } = null!;
}
