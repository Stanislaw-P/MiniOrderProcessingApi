using Microsoft.Extensions.DependencyInjection;
using MiniOrderProcessingApi.Interfaces;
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

    [Fact]
    public void SingletonRegistration_SharesRepositoryAcrossScopes()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        using var provider = services.BuildServiceProvider();
        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();

        var firstRepository = firstScope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var secondRepository = secondScope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var order = new OrderBuilder().Build();

        firstRepository.Add(order);
        var savedOrder = secondRepository.GetById(order.Id);

        Assert.Same(firstRepository, secondRepository);
        Assert.NotNull(savedOrder);
        Assert.Equal(order.Id, savedOrder.Id);
    }
}
