using MiniOrderProcessingApi.Models;

namespace MiniOrderProcessingApi.Tests.Builders;

internal class OrderBuilder
{
    private Guid? _id;
    private string? _productName;

    public OrderBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public OrderBuilder WithProductName(string name)
    {
        _productName = name;
        return this;
    }

    public Order Build()
    {
        return new Order
        {
            Id = _id ?? Guid.NewGuid(),
            ProductName = _productName ?? "Тестовый товар"
        };
    }
}
