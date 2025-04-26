using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Reservations;
using Reservations.Reservations;
using ResConfig = Reservations.Reservations.Config;
using PassConfig = Reservations.Passengers.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("reservations") ?? throw new ArgumentException())
    .AddReservationsModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.AddMassTransitRabbitMq<ICommandBus>(
    "rabbit",
    massTransitConfiguration: config => {
        ResConfig.AddCommandHandlers(config);
        PassConfig.AddCommandHandlers(config);
    }
);

builder.AddMassTransitRabbitMq<IEventBus>("rabbit");

var app = builder
    .Build()
    .MapDefaultEndpoints();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();