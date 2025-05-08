using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Users;
using Users.Users;
using Config = Users.Users.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("users") ?? throw new ArgumentException())
    .AddUserModule()
    .AddControllers()
    .Services
    .AddSwaggerGen();

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});


builder.AddMassTransitRabbitMq<ICommandBus>("rabbit", massTransitConfiguration: Config.AddCommandHandlers);

builder.AddMassTransitRabbitMq<IEventBus>("rabbit", massTransitConfiguration: Config.AddEventHandlers);

var app = builder
    .Build()
    .MapDefaultEndpoints();

//app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
