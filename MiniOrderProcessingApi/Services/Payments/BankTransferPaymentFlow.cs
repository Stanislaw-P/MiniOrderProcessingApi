using System;
using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class BankTransferPaymentFlow : PaymentFlow
{
    protected override IPaymentProcessor CreateProcessor()
    {
        return new BankTransferPaymentProcessor();
    }
}
