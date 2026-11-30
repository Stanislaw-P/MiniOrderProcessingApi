using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class CardPaymentProcessor : IPaymentProcessor
{
    private readonly FakeCardGateway _gateway;

    public CardPaymentProcessor(FakeCardGateway gateway)
    {
        _gateway = gateway;
    }

    public string Process(Guid orderId)
    {
        var responseCode = _gateway.Charge(orderId.ToString());
        return responseCode == 0 ? "approved" : "declined";
    }
}
