using MiniOrderProcessingApi.Services.Payments;
using Xunit;

namespace MiniOrderProcessingApi.Tests.Payments;

public class CardPaymentProcessorTests
{
    [Theory]
    [InlineData(0, "approved")]
    [InlineData(1, "declined")]
    public void Process_MapsGatewayCodeToPaymentStatus(int responseCode, string expectedStatus)
    {
        var gateway = new FakeCardGateway(responseCode);
        var processor = new CardPaymentProcessor(gateway);

        var status = processor.Process(Guid.NewGuid());

        Assert.Equal(expectedStatus, status);
    }
}
