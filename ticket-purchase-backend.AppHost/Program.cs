using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var rabbit = builder
    .AddRabbitMQ("rabbit")
    .WithAnnotation(new ContainerImageAnnotation { Image = "rabbitmq:3-management" })
    .WithEndpoint(name: "management", scheme: "http", targetPort: 15672);

var postgres = builder
    .AddPostgres("postgres")  
    .WithEnvironment("POSTGRES_MULTIPLE_DATABASES", "users,orders,reservations,flights,tickets")
    .WithInitBindMount("./Postgres/Init")
    //.WithPgAdmin()
    .WithPgWeb(x => x.WithExternalHttpEndpoints().PublishAsContainer());



var usersDb = postgres.AddDatabase("users");
var ordersDb = postgres.AddDatabase("orders");
var reservationsDb = postgres.AddDatabase("reservations");
var flightsDb = postgres.AddDatabase("flights");
var ticketsDb = postgres.AddDatabase("tickets");

builder.AddProject<Projects.Reservations2_Api>("reservations2-api")
    .WithReference(reservationsDb)
    .WithReference(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Users_Api>("users-api") 
    .WithReference(usersDb)
    .WithReference(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Orders_Api>("orders-api")
    .WithReference(ordersDb)
    .WithReference(rabbit)
    .WithReplicas(1);

builder
    .AddProject<Projects.Flights_Api>("flights-api")
    .WithReference(flightsDb)
    .WithReference(rabbit)
    .WithReplicas(1);

builder.AddProject<Projects.Tickets_Api>("tickets-api")
    .WithReference(ticketsDb)
    .WithReference(rabbit)
    .WithReplicas(1);
builder.Build().Run();