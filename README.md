# Parking Garage API

ASP.NET Core Web API (.NET 10) with PostgreSQL and Entity Framework Core. Records cars entering and leaving a parking garage and calculates the parking fee.

## Endpoints

| Method | Path       | Description                                              |
|--------|------------|----------------------------------------------------------|
| POST   | `/entries` | A car enters. Body: `{ "licensePlate": "AB-123-C" }`    |
| POST   | `/exits`   | A car leaves. Returns the parking time and the fee.      |
| GET    | `/status`  | Free spaces and the cars that are inside.                |

Every endpoint is documented with examples in Swagger UI at `/swagger`.

## Rules

- A car cannot enter when the garage is full or when the same plate is already inside.
- A car cannot leave when it is not inside.
- The first 30 minutes are free. After that every started hour costs 2 euro, with a maximum of 15 euro for each period of 24 hours.
- Capacity and tariff are configuration, see below.

## Project layout

```
src/ParkingGarage.Domain          Entity, fee calculation, license plate rules, domain exceptions. No dependencies.
src/ParkingGarage.Application     Use cases (ParkingService), configuration options, ports (repository, unit of work).
src/ParkingGarage.Infrastructure  EF Core and PostgreSQL: DbContext, mappings, repository, unit of work, migrations.
src/ParkingGarage.Api             Controllers, request and response models, error handling, Swagger, Serilog, composition root.
                                  Endpoint documentation (summaries, examples, response codes) is in src/ParkingGarage.Api/Docs.
docs/                             Database design and error codes.
```

Dependencies point inwards: `Api` -> `Application` and `Infrastructure`, `Infrastructure` -> `Application` -> `Domain`.

## Error handling

Every failed request returns the same body with a stable `internalCode`, for example `2001` when the garage is full. The codes, the response format and how to add an error are described in [docs/error-codes.md](docs/error-codes.md). The texts live in `src/ParkingGarage.Api/errorCatalog.json`.

## Configuration

Settings live in `src/ParkingGarage.Api/appsettings.json` and can be overridden with environment variables (`__` replaces `:`).

| Setting                        | Meaning                                              |
|--------------------------------|------------------------------------------------------|
| `Garage:Capacity`              | Number of parking spaces                             |
| `Garage:Currency`              | Currency code of all amounts                         |
| `Garage:Tariff:FreeMinutes`    | Free minutes at the start of a stay                  |
| `Garage:Tariff:HourlyRate`     | Price per started hour                               |
| `Garage:Tariff:DailyCap`       | Maximum price per period of 24 hours                 |
| `ConnectionStrings:Default`    | PostgreSQL connection string                         |
| `Database:MigrateOnStartup`    | Apply pending migrations when the app starts         |
| `Swagger:Enabled`              | Serve Swagger UI                                     |
| `Serilog:*`                    | Log levels and sinks, see `appsettings.{Environment}.json` |

The configuration is validated at startup. The app refuses to start when a value is missing or invalid.

## Logging

Serilog, configured entirely from configuration. Levels and overrides are in `appsettings.json`. The sink is chosen per environment: readable text in `Development`, one JSON object per line in `Production`.

## Run and debug

**Everything in Docker:** `docker compose up --build` starts PostgreSQL and the API. Swagger UI is at http://localhost:5080/swagger.

**From the IDE.** Requirements: .NET 10 SDK, and a PostgreSQL database that matches `ConnectionStrings:Default`. The included `docker-compose.yml` starts one:

```bash
docker compose up -d db
```

**VS Code:** open the repository folder, press `F5` and choose
- `Parking Garage API + database (Docker)`: starts the database, builds and starts debugging, or
- `Parking Garage API`: builds and starts debugging against a database you started yourself.

**Visual Studio:** open `ParkingGarage.slnx`, set `ParkingGarage.Api` as startup project and press `F5`.

**Command line:** `dotnet run --project src/ParkingGarage.Api`

Swagger UI opens at http://localhost:5080/swagger. Breakpoints work in all four projects.

## Tests

```bash
dotnet test ParkingGarage.slnx
```

| Project                            | Content |
|------------------------------------|---------|
| `tests/ParkingGarage.UnitTests`        | xUnit with Moq. Fee calculation (many examples), plate rules, `ParkingService` with mocked repository and unit of work, options validation, error catalogue and exception middleware. No database needed. |
| `tests/ParkingGarage.IntegrationTests` | xUnit with `WebApplicationFactory` and a real PostgreSQL started by Testcontainers. All endpoints, error responses, fees stored in the database, concurrent requests and the Swagger document. **Docker must be running.** |

The clock is replaced by `FakeTimeProvider`, so tests of parking time do not wait. Assertions use the xUnit `Assert` class.

CI (`.github/workflows/ci.yml`) builds, runs both test projects and builds the Docker image on every push and pull request.

## Database migrations

The first migration is created once with the EF Core tools:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/ParkingGarage.Infrastructure --startup-project src/ParkingGarage.Api --output-dir Persistence/Migrations
```

After that the app applies migrations itself at startup. The database design is described in [docs/database-design.md](docs/database-design.md).
