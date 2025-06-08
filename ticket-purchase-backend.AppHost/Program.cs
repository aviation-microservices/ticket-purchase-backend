using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder
    .AddRabbitMQ("rabbit")
    .WithManagementPlugin();

var postgres = builder
    .AddPostgres("postgres")
    .WithEnvironment("POSTGRES_MULTIPLE_DATABASES", "users,orders,reservations,flights,tickets")
    .WithInitBindMount("./Postgres/Init")
    .WithPgWeb(x => x.WithExternalHttpEndpoints().PublishAsContainer());



var usersDb = postgres.AddDatabase("users");
var ordersDb = postgres.AddDatabase("orders");
var reservationsDb = postgres.AddDatabase("reservations");
var flightsDb = postgres.AddDatabase("flights");
var ticketsDb = postgres.AddDatabase("tickets");

builder.AddProject<Projects.Reservations2_Api>("reservations2-api")
    .WithReference(reservationsDb)
    .WithReference(rabbit)
    .WaitFor(reservationsDb)
    .WaitFor(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Users_Api>("users-api") 
    .WithReference(usersDb)
    .WithReference(rabbit)
    .WaitFor(usersDb)
    .WaitFor(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(ordersDb)
    .WithReference(rabbit)
    .WaitFor(ordersDb)
    .WaitFor(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Flights_Api>("flights-api")
    .WithReference(flightsDb)
    .WithReference(rabbit)
    .WaitFor(flightsDb)
    .WaitFor(rabbit)
    .WithReplicas(1);

builder.AddProject<Projects.Tickets_Api>("tickets-api")
    .WithReference(ticketsDb)
    .WithReference(rabbit)
    .WaitFor(ticketsDb)
    .WaitFor(rabbit)
    .WithReplicas(1);

builder.Build().Run();