using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Reservations;
using Reservations.Reservations;
using ResConfig = Reservations.Reservations.Config;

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
    massTransitConfiguration: x =>
    {
        ResConfig.AddCommandHandlers(x);
        ResConfig.AddSaga(x);
    }
);

builder.AddMassTransitRabbitMq<IEventBus>("rabbit");

var app = builder
    .Build();

//app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();