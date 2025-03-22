using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Users.Users;

namespace Users;

public static class Config
{
    public static IServiceCollection AddUserModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureUser())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddUser();
}