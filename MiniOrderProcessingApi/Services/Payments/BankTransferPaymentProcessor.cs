using System;
using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class BankTransferPaymentProcessor : IPaymentProcessor
{
    public string Process(Guid orderId)
    {
        return "pending";
    }
}
