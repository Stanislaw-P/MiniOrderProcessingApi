using MiniOrderProcessingApi.Interfaces;

namespace MiniOrderProcessingApi.Services.Payments;

public class LoggingPaymentProcessor : IPaymentProcessor
{
    private readonly IPaymentProcessor _inner;
    private readonly ILogger<LoggingPaymentProcessor> _logger;

    public LoggingPaymentProcessor(IPaymentProcessor inner, ILogger<LoggingPaymentProcessor> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public string Process(Guid orderId)
    {
        var status = _inner.Process(orderId);
        _logger.LogInformation("Payment for order {OrderId} finished with status {PaymentStatus}", orderId, status);
        return status;
    }
}
