using System;
using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class CardPaymentProcessor : IPaymentProcessor
{
    public string Process(Guid orderId)
    {
        return "approved";
    }
}
