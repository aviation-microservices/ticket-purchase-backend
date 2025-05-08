using Core.Marten.Commands;
using Core.Marten.Events;
using Marten;
using Marten.Exceptions;
using MassTransit;
using Reservations;
using Reservations.Reservations;
using System.Reflection;
using System.Xml.Linq;
using Quartz;
using ResConfig = Reservations.Reservations.Config;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddServiceDefaults()
    .Services
    .AddNpgsqlDataSource(builder.Configuration.GetConnectionString("reservations") ?? throw new ArgumentException())
    .AddReservationsModule()
    .AddControllers()
    .Services
    .AddQuartz(q => q.UseMicrosoftDependencyInjectionJobFactory())
    .AddQuartzHostedService(q => q.WaitForJobsToComplete = true)
    .AddSwaggerGen();

builder.Services.AddCors(o =>
{
    o.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddMassTransit<ICommandBus>(x =>
{
    x.SetKebabCaseEndpointNameFormatter();
    x.SetInMemorySagaRepositoryProvider();
    x.AddQuartzConsumers();
    x.AddMessageScheduler(new Uri("queue:scheduler"));

    ResConfig.AddCommandHandlers(x);
    ResConfig.AddSaga(x);

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri(builder.Configuration["ConnectionStrings:" + "rabbit"] ?? string.Empty));
        cfg.UseMessageScheduler(new Uri("queue:scheduler"));
        cfg.ConfigureEndpoints(context);
    });
});


builder.AddMassTransitRabbitMq<IEventBus>("rabbit");

var app = builder
    .Build();

//app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.UseCors("AllowAll");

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