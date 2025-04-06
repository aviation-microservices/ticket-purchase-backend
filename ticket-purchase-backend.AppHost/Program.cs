using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var rabbitCommand = builder
    .AddRabbitMQ("rabbitCommand")
    .WithAnnotation(new ContainerImageAnnotation { Image = "rabbitmq:3-management" })
    .WithEndpoint(name: "management", scheme: "http", targetPort: 15672);

var rabbitEvent = builder
    .AddRabbitMQ("rabbitEvent")
    .WithAnnotation(new ContainerImageAnnotation { Image = "rabbitmq:3-management" })
    .WithEndpoint(name: "management", scheme: "http", targetPort: 15673);

var postgres = builder
    .AddPostgres("postgres")
    .WithEnvironment("POSTGRES_MULTIPLE_DATABASES", "users,orders,reservations,flights,tickets")
    .WithBindMount(
        "./Postgres/Init",
        "/docker-entrypoint-initdb.d")
    //.WithPgAdmin()
    .WithPgWeb();

var usersDb = postgres.AddDatabase("users");
var ordersDb = postgres.AddDatabase("orders");
var reservationsDb = postgres.AddDatabase("reservations");
var flightsDb = postgres.AddDatabase("flights");
var ticketsDb = postgres.AddDatabase("tickets");

builder
    .AddProject<Projects.Users_Api>("users-api") 
    .WithReference(usersDb)
    .WithReference(rabbitCommand);

builder.AddProject<Projects.Tickets_Api>("tickets-api")
    .WithReference(ticketsDb)
    .WithReference(rabbitCommand);

builder.Build().Run();