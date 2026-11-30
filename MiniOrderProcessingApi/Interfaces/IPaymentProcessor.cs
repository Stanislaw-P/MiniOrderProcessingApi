using System;

namespace MiniOrderProcessingApi.Interfaces;

public interface IPaymentProcessor
{
    string Process(Guid orderId);
}
