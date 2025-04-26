using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder
    .AddRabbitMQ("rabbit")
    .WithAnnotation(new ContainerImageAnnotation { Image = "rabbitmq:3-management" })
    .WithEndpoint(name: "management", scheme: "http", targetPort: 15672);

var postgres = builder
    .AddPostgres("postgres")
    .WithEnvironment("POSTGRES_MULTIPLE_DATABASES", "users,orders,reservations,flights,tickets")
    .WithBindMount(
        "./Postgres/Init",
        "/docker-entrypoint-initdb.d")
    .WithPgAdmin()
    .WithPgWeb(x => x.WithExternalHttpEndpoints().PublishAsContainer());

var usersDb = postgres.AddDatabase("users");
var ordersDb = postgres.AddDatabase("orders");
var reservationsDb = postgres.AddDatabase("reservations");
var flightsDb = postgres.AddDatabase("flights");
var ticketsDb = postgres.AddDatabase("tickets");

builder
    .AddProject<Projects.Users_Api>("users-api") 
    .WithReference(usersDb)
    .WithReference(rabbit);

builder.AddProject<Projects.Reservations_Api>("reservations-api")
    .WithReference(reservationsDb)
    .WithReference(rabbit);

builder
    .AddProject<Projects.Flights_Api>("flights-api")
    .WithReference(flightsDb)
    .WithReference(rabbit);

builder.AddProject<Projects.Tickets_Api>("tickets-api")
    .WithReference(ticketsDb)
    .WithReference(rabbitCommand);

builder.Build().Run();