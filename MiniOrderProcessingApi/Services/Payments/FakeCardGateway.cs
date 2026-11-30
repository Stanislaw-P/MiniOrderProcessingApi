namespace MiniOrderProcessingApi.Services.Payments;

public class FakeCardGateway
{
    private readonly int _responseCode;

    public FakeCardGateway(int responseCode)
    {
        _responseCode = responseCode;
    }

    public int Charge(string orderReference)
    {
        return _responseCode;
    }
}
