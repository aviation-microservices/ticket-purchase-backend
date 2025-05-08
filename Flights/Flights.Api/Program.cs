using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Flights;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("flights") ?? throw new ArgumentException())
    .AddAirplaneModule()
    .AddFlightModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: Flights.Config.AddCommandHandlers);

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.AddMassTransitRabbitMq<IEventBus>("rabbit");

var app = builder
    .Build()
    .MapDefaultEndpoints();

//app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();