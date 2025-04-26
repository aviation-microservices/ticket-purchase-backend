using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Tickets.Tickets.ValidatingTicket;
using Tickets.Tickets.CreatingTicket;
using Tickets.Tickets.CancellingTicket;

namespace Tickets.Tickets;

public static class Config
{
    internal static IServiceCollection AddTicket(this IServiceCollection services) =>
        services.AddRepository<Ticket>();
    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<HandleCreateTicket>();
        services.AddConsumer<HandleValidateTicket>();
        services.AddConsumer<HandleCancelTicket>();
    }
    internal static void ConfigureTicket(this StoreOptions options)
    {
        options.Projections.Snapshot<Ticket>(SnapshotLifecycle.Inline);
    }
}
