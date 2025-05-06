using Core.Marten.Rabbit;
using Marten;
using Marten.Events;
using Marten.Events.Daemon.Resiliency;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Users.Users;
using Users.Users.SigningInUser;

namespace Users;

public static class Config
{
    public static IServiceCollection AddUserModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureUser())
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .Services
            .AddUser();
}