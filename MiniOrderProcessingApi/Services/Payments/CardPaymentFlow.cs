using System;
using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class CardPaymentFlow : PaymentFlow
{
    protected override IPaymentProcessor CreateProcessor()
    {
        return new CardPaymentProcessor();
    }
}
