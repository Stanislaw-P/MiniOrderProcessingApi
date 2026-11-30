using MiniOrderProcessingApi.Repositories;
using MiniOrderProcessingApi.Tests.Builders;
using Xunit;

namespace MiniOrderProcessingApi.Tests.Repositories;

public class InMemoryOrderRepositoryTests
{
    [Fact]
    public void GetById_ReturnsSavedOrder()
    {
        var id = Guid.NewGuid();
        var order = new OrderBuilder()
            .WithId(id)
            .WithProductName("Книга")
            .Build();
        var repository = new InMemoryOrderRepository();
        repository.Add(order);

        var result = repository.GetById(id);

        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Книга", result.ProductName);
    }
}
