using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Orders;
using Orders.Orders;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("orders") ?? throw new ArgumentException())
    .AddOrderModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: x=>
{
    Orders.Orders.Config.AddCommandHandlers(x);
    Orders.Payments.Config.AddCommandHandlersPayments(x);
    Orders.Orders.Config.AddSaga(x);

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
