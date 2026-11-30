using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class CardPaymentFlow : PaymentFlow
{
    private readonly ILogger<LoggingPaymentProcessor> _logger;

    public CardPaymentFlow(ILogger<LoggingPaymentProcessor> logger)
    {
        _logger = logger;
    }

    protected override IPaymentProcessor CreateProcessor()
    {
        var gateway = new FakeCardGateway(responseCode: 0);
        var processor = new CardPaymentProcessor(gateway);
        return new LoggingPaymentProcessor(processor, _logger);
    }
}
