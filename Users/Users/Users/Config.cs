
using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Users.Users.RegisteringUser;
using Users.Users.RemovingUser;
using Users.Users.SigningInUser;
using Users.Users.SigningOutUser;
using Core.Marten.Rabbit;
using JasperFx.CodeGeneration.Frames;
using Users.Users.GettingShortUserInfo;

namespace Users.Users;

public static class Config
{
    internal static IServiceCollection AddUser(this IServiceCollection services) =>
        services
            .AddRepository<User>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<HandleRegisterUser>();
        services.AddConsumer<HandleSignInUser>();
        services.AddConsumer<HandleSignOutUser>();
        services.AddConsumer<HandleRemoveUser>();
    }

    public static void AddEventHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<ShortUserInfoHandler>();
    }

    internal static void ConfigureUser(this StoreOptions options)
    {
        options.Projections.Snapshot<User>(SnapshotLifecycle.Inline);
        options.Projections.Add<ShortUserInfoProjection>(ProjectionLifecycle.Inline);
    }
}   