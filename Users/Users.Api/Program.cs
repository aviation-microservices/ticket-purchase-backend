using Core.Marten.Commands;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Users;
using Users.Users;
using Config = Users.Users.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("users") ?? throw new ArgumentException())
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
