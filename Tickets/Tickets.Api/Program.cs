using Core.Marten.Commands;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Tickets;
using Tickets.Tickets;
using Config = Tickets.Tickets.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("tickets") ?? throw new ArgumentException())
    .AddUserModule()
    .AddControllers()
    .Services.AddSwaggerGen();

builder
    .AddServiceDefaults()
    .AddMassTransitRabbitMq<ICommandBus>("rabbitCommand", massTransitConfiguration: Config.AddCommandHandlers);

var app = builder
    .Build()
    .MapDefaultEndpoints();

//var store = app.Services.GetRequiredService<IDocumentStore>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
