using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Tickets;
using Tickets.Tickets;
using Config = Tickets.Tickets.Config;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("tickets") ?? throw new ArgumentException())
    .AddUserModule()
    .AddControllers()
    .Services.AddSwaggerGen();

builder
    .AddServiceDefaults()
    .AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: Config.AddCommandHandlers);

builder.AddMassTransitRabbitMq<IEventBus>("rabbit");

var app = builder
    .Build()
    .MapDefaultEndpoints();

//var store = app.Services.GetRequiredService<IDocumentStore>();

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAll");

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
