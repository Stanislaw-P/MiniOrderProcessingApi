using Xunit;

namespace MiniOrderProcessingApi.Tests.Builders;

public class OrderBuilderTests
{
    [Fact]
    public void Build_ProducesIndependentOrders()
    {
        var builder = new OrderBuilder().WithProductName("Книга");
        var firstOrder = builder.Build();

        var secondOrder = builder.WithProductName("Блокнот").Build();

        Assert.Equal("Книга", firstOrder.ProductName);
        Assert.Equal("Блокнот", secondOrder.ProductName);
        Assert.NotSame(firstOrder, secondOrder);
    }

    [Fact]
    public void Build_UsesDefaultNameAndGeneratesNewIdEachTime()
    {
        var builder = new OrderBuilder();
        var firstOrder = builder.Build();
        var firstId = firstOrder.Id;

        var secondOrder = builder.Build();

        Assert.Equal("Тестовый товар", firstOrder.ProductName);
        Assert.Equal("Тестовый товар", secondOrder.ProductName);
        Assert.NotEqual(Guid.Empty, firstId);
        Assert.NotEqual(Guid.Empty, secondOrder.Id);
        Assert.NotEqual(firstId, secondOrder.Id);
    }
}
