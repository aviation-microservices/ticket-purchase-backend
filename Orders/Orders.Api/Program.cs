using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Orders;
using Orders.Orders;
using Config = Orders.Orders.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("orders") ?? throw new ArgumentException())
    .AddOrderModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: x=>
{
    Config.AddCommandHandlers(x);
    Config.AddSaga(x);
});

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
