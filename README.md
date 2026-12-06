# Ticket Purchase Backend

A modular .NET 9 backend for an airline ticket-purchase system. The solution uses an event-sourced, CQRS-style architecture and separates users, flights, and reservations into independent ASP.NET Core services. A .NET Aspire AppHost coordinates PostgreSQL, RabbitMQ, the APIs, dashboards, and health/telemetry configuration.

## Architecture

The solution contains three API/domain modules:

- **Users** — registration, sign-in/sign-out, and user removal.
- **Flights** — airplane and flight management.
- **Reservations** — passenger management and reservation creation/finalization.

Cross-cutting projects provide shared infrastructure:

- `Core.Marten` — repository, aggregate, command bus, event bus, and query abstractions.
- `ticket-purchase-backend.AppHost` — Aspire orchestration for infrastructure and services.
- `ticket-purchase-backend.ServiceDefaults` — shared health checks, service discovery, resilience, and OpenTelemetry configuration.

Commands and events are handled with MassTransit/RabbitMQ. Marten stores event streams and provides inline snapshots for the domain aggregates in PostgreSQL.

## Technology stack

- .NET 9 / ASP.NET Core
- .NET Aspire 9
- Marten 7
- PostgreSQL
- RabbitMQ 3
- MassTransit
- OpenTelemetry
- Swashbuckle/Swagger
- Docker and Docker Compose

## API overview

### Users

Base route: `/api/User`

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/User/{id}` | Get a user |
| `POST` | `/api/User/Register` | Register a user |
| `POST` | `/api/User/SignIn` | Sign in a user |
| `GET` | `/api/User/{id}/Logout` | Sign out a user |
| `DELETE` | `/api/User/{id}` | Remove a user |

### Flights

Base routes: `/api/Airplane` and `/api/Flight`

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/Airplane/AddAirplane` | Add an airplane |
| `DELETE` | `/api/Airplane/RemoveAirplane/{airplaneId}` | Remove an airplane |
| `POST` | `/api/Flight/AddFlight` | Add a flight |
| `DELETE` | `/api/Flight/RemoveFlight/{flightId}` | Remove a flight |

### Reservations

Base routes: `/api/Passenger` and `/api/Reservation`

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/Passenger/Add` | Add a passenger |
| `DELETE` | `/api/Passenger/{id}` | Remove a passenger |
| `GET` | `/api/Reservation` | List reservations |
| `GET` | `/api/Reservation/{id}` | Get a reservation |
| `POST` | `/api/Reservation/Make` | Make a reservation |
| `POST` | `/api/Reservation/{id}/Finalize` | Finalize/pay for a reservation |

Request DTOs are available in each API project's `Requests` folder.

## Infrastructure

The AppHost creates a PostgreSQL container with databases for `users`, `orders`, `reservations`, `flights`, and `tickets`. The initialization script is mounted from `ticket-purchase-backend.AppHost/Postgres/Init`; pgAdmin and pgweb are also available through Aspire.

RabbitMQ is created with the management plugin, and the APIs use it for command and event transport. OpenTelemetry export and health-check endpoints are configured through `ServiceDefaults`.

Generated ASP.NET Aspire deployment assets for Docker Compose are included in `ticket-purchase-backend.AppHost/aspirate-output`.

## Solution structure

```text
Ticket Purchase Backend
├── Core.Marten/                 # Shared Marten, bus, and repository abstractions
├── Core.OldProject/             # Retained legacy aggregate/repository implementation
├── Users/
│   ├── Users/                   # User domain and command handlers
│   └── Users.Api/               # User HTTP API
├── Flights/
│   ├── Flights/                 # Flight and airplane domains
│   └── Flights.Api/             # Flight HTTP API
├── Reservations/
│   ├── Reservations/            # Reservation and passenger domains
│   └── Reservations.Api/        # Reservation HTTP API
├── ticket-purchase-backend.AppHost/
└── ticket-purchase-backend.ServiceDefaults/
```

## License

This project is licensed under the MIT License. See [LICENSE.txt](LICENSE.txt).
