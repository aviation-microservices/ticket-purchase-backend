using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tickets.Tickets;

namespace Tickets;

public static class Config
{
    public static IServiceCollection AddUserModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureTicket())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddTicket();
}