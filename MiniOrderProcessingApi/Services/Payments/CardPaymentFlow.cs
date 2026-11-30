using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class CardPaymentFlow : PaymentFlow
{
    protected override IPaymentProcessor CreateProcessor()
    {
        var gateway = new FakeCardGateway(responseCode: 0);
        return new CardPaymentProcessor(gateway);
    }
}
