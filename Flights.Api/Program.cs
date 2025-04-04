using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Flights;
using Flights.Airplanes;
using Config = Flights.Airplanes.Config;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("flights") ?? throw new ArgumentException())
    .AddAirplaneModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: Config.AddCommandHandlers);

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