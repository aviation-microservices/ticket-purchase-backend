using Marten;
using Microsoft.Extensions.DependencyInjection;
using Orders.Orders;

namespace Orders;

public static class Config
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureOrder())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddOrder();
}