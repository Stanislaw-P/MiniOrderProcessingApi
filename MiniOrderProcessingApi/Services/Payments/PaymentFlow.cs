using System;
using MiniOrderProcessingApi.Interfaces;
using MiniOrderProcessingApi.Models;

namespace MiniOrderProcessingApi.Services.Payments;

public abstract class PaymentFlow
{
    protected abstract IPaymentProcessor CreateProcessor();

    public PaymentResult Pay(Guid orderId)
    {
        IPaymentProcessor processor = CreateProcessor();
        var status = processor.Process(orderId);

        var result = new PaymentResult
        {
            OrderId = orderId,
            Status = status
        };

        return result;
    }
}
