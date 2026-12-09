# Parking Garage

A parking garage system: an ASP.NET Core Web API (.NET 10) with PostgreSQL and Entity Framework Core, and a small Blazor web page on top of it. The API records cars entering and leaving and calculates the parking fee. The page shows the occupancy, lets you enter and exit cars and browses the history.

| Part | What | Address |
|------|------|---------|
| API  | `src/ParkingGarage.Api`, with Swagger UI | http://localhost:5080/swagger |
| Web  | `src/ParkingGarage.Web`, Blazor page     | http://localhost:5090         |

Documentation index: [docs/README.md](docs/README.md).

## Quick start

The only requirement is Docker:

```bash
docker compose up --build
```

Then open http://localhost:5090 for the web page or http://localhost:5080/swagger for the API. Stop with `Ctrl+C`; `docker compose down` removes the containers, add `-v` to also remove the data.

## Run and debug

Requirements: .NET 10 SDK and Docker (for PostgreSQL). Without Docker, any PostgreSQL that matches `ConnectionStrings:Default` works.

### VS Code (recommended)

Open the repository folder, press `F5` and pick a launch profile:

| Profile | Starts |
|---------|--------|
| `API + Web + database (Docker)` | PostgreSQL in Docker, then the API and the web page, both with the debugger attached. Opens Swagger and the page in the browser. |
| `API + Web`                     | The API and the web page. Use it when PostgreSQL is already running. |
| `Parking Garage API + database (Docker)` | PostgreSQL, then only the API. |
| `Parking Garage API`            | Only the API. |
| `Parking Garage Web`            | Only the web page. It needs the API at `ParkingApi:BaseUrl`. |

Breakpoints work in all projects. The debugger of a combined profile stops both parts together (`Shift+F5`). Docker Desktop must be running for the profiles that include the database.

### Visual Studio

Open `ParkingGarage.slnx`, choose **Configure Startup Projects**, select **Multiple startup projects** and set `ParkingGarage.Api` and `ParkingGarage.Web` to **Start**. Start PostgreSQL first with `docker compose up -d db`.

### Command line

```bash
docker compose up -d db                         # PostgreSQL
dotnet run --project src/ParkingGarage.Api      # terminal 1, http://localhost:5080
dotnet run --project src/ParkingGarage.Web      # terminal 2, http://localhost:5090
```

## Web page

One page, `http://localhost:5090`:

- **Occupancy**: capacity, occupied and free spaces.
- **Gate**: type a license plate and press *Enter* or *Exit*. A successful exit shows the parking time and the fee. Errors show the message and the error code of the API.
- **Cars inside**: the cars that are inside now.
- **History**: every stay, one page at a time. Filter by plate text, status and entry date, sort by clicking a column header, choose the rows per page.
- **API status**: a dot shows whether the API is online. The page checks `/health/ready` every few seconds. When the API or its database is down, a red message appears, the gate buttons are disabled, and everything reloads by itself when the API is back. *Check now* tries again at once.

Times are shown in UTC. The page talks to the API over HTTP only and does not reference the API code. The address of the API is the setting `ParkingApi:BaseUrl`.

## Endpoints

| Method | Path       | Description                                                              |
|--------|------------|--------------------------------------------------------------------------|
| POST   | `/entries` | A car enters. Body: `{ "licensePlate": "AB-123-C" }`                     |
| POST   | `/exits`   | A car leaves. Returns the parking time and the fee.                      |
| GET    | `/status`  | Free spaces and the cars that are inside.                                |
| GET    | `/stays`   | History of all stays with paging, filters and sorting.                   |

Every endpoint is documented with examples in Swagger UI at `/swagger`.

### Health checks

| Method | Path            | Description |
|--------|-----------------|-------------|
| GET    | `/health/live`  | The process is running. No dependencies are checked. |
| GET    | `/health/ready` | The API can serve requests: checks that the database answers (3 second limit). |

Both return `200` when healthy and `503` when not, with a small JSON body:

```json
{
  "status": "Unhealthy",
  "totalDurationMs": 3004,
  "checks": [
    { "name": "database", "status": "Unhealthy", "description": "The database does not answer.", "durationMs": 3001 }
  ]
}
```

They are not part of Swagger and are not written to the request log at normal log levels. In Docker Compose the `api` container uses `/health/ready` as its health check, see `docker compose ps`. The web page polls the same endpoint.

### Paging and filters of `GET /stays`

| Parameter      | Meaning                                                                           | Default      |
|----------------|-----------------------------------------------------------------------------------|--------------|
| `page`         | Page number, starting at 1                                                        | `1`          |
| `pageSize`     | Rows per page, at most `StayHistory:MaxPageSize`                                  | `StayHistory:DefaultPageSize` |
| `licensePlate` | Plate contains this text. Case, spaces and hyphens are ignored.                   |              |
| `status`       | `All`, `Inside` or `Left`                                                         | `All`        |
| `from`, `to`   | Entry time range, inclusive, in UTC (`2026-12-09T00:00:00Z`)                      |              |
| `sortBy`       | `EnteredAt`, `LeftAt`, `Fee` or `LicensePlate`                                    | `EnteredAt`  |
| `sortDirection`| `Ascending` or `Descending`                                                       | `Descending` |

The response contains `items`, `page`, `pageSize`, `totalCount`, `totalPages` and `currency`. A page after the last one returns an empty list.

```
GET /stays?status=Left&licensePlate=ab&sortBy=Fee&sortDirection=Descending&page=1&pageSize=10
```

### Test data and performance

`scripts/seed-stays.ps1` (or `.sh`) fills the database with a chosen number of realistic stays, for example one million, so the paging, filters and sorting of `GET /stays` can be tried on a large table. `scripts/explain-history.ps1` shows the query plans. How to run them and what to look at is in [docs/performance-testing.md](docs/performance-testing.md).

```powershell
./scripts/seed-stays.ps1 -Count 1000000 -Reset
```

## Rules

- A car cannot enter when the garage is full or when the same plate is already inside.
- A car cannot leave when it is not inside.
- The first 30 minutes are free. After that every started hour costs 2 euro, with a maximum of 15 euro for each period of 24 hours.
- Capacity and tariff are configuration, see below.

## Project layout

```
src/ParkingGarage.Domain          Entity, fee calculation, license plate rules, domain exceptions. No dependencies.
src/ParkingGarage.Application     Use cases (ParkingService, StayHistoryService), configuration options, ports (repositories, unit of work).
src/ParkingGarage.Infrastructure  EF Core and PostgreSQL: DbContext, mappings, repository, queries, unit of work, migrations.
src/ParkingGarage.Api             Controllers, request and response models, error handling, Swagger, Serilog, composition root.
                                  Endpoint documentation (summaries, examples, response codes) is in src/ParkingGarage.Api/Docs.
src/ParkingGarage.Web             Blazor web page. Talks to the API over HTTP with a typed client.
tests/                            Unit tests, integration tests and tests of the web client.
docs/                             Database design, error codes and performance testing.
scripts/                          Test data generator and query plans for the history endpoint.
```

Dependencies point inwards: `Api` -> `Application` and `Infrastructure`, `Infrastructure` -> `Application` -> `Domain`. `Web` depends on none of them.

## Error handling

Every failed request returns the same body with a stable `internalCode`, for example `2001` when the garage is full. The codes, the response format and how to add an error are described in [docs/error-codes.md](docs/error-codes.md). The texts live in `src/ParkingGarage.Api/errorCatalog.json`.

How the projects fit together and what happens on each request: [docs/architecture.md](docs/architecture.md), or open [docs/architecture.html](docs/architecture.html) in a browser for the interactive version.

## Configuration

Settings can be overridden with environment variables (`__` replaces `:`).

### API (`src/ParkingGarage.Api/appsettings.json`)

| Setting                        | Meaning                                              |
|--------------------------------|------------------------------------------------------|
| `Garage:Capacity`              | Number of parking spaces                             |
| `Garage:Currency`              | Currency code of all amounts                         |
| `Garage:Tariff:FreeMinutes`    | Free minutes at the start of a stay                  |
| `Garage:Tariff:HourlyRate`     | Price per started hour                               |
| `Garage:Tariff:DailyCap`       | Maximum price per period of 24 hours                 |
| `StayHistory:DefaultPageSize`  | Rows per page of `GET /stays` when none is requested |
| `StayHistory:MaxPageSize`      | Largest page that can be requested                   |
| `ConnectionStrings:Default`    | PostgreSQL connection string                         |
| `Database:MigrateOnStartup`    | Apply pending migrations when the app starts         |
| `Swagger:Enabled`              | Serve Swagger UI                                     |
| `Serilog:*`                    | Log levels and sinks, see `appsettings.{Environment}.json` |

### Web (`src/ParkingGarage.Web/appsettings.json`)

| Setting                  | Meaning                                                 |
|--------------------------|---------------------------------------------------------|
| `ParkingApi:BaseUrl`     | Address of the API                                      |
| `ParkingApi:TimeoutSeconds` | How long the page waits for the API                  |
| `Ui:HistoryPageSize`     | Rows per page in the history grid when the page opens   |
| `Ui:HealthCheckIntervalSeconds` | How often the page checks `/health/ready` (1 to 300) |

The configuration is validated at startup. The apps refuse to start when a value is missing or invalid.

## Logging

The API uses Serilog, configured entirely from configuration. Levels and overrides are in `appsettings.json`. The sink is chosen per environment: readable text in `Development`, one JSON object per line in `Production`. The web page uses the standard ASP.NET Core logging, configured in its `appsettings.json`.

## Tests

```bash
dotnet test ParkingGarage.slnx
```

| Project                                | Content |
|----------------------------------------|---------|
| `tests/ParkingGarage.UnitTests`        | xUnit with Moq. Fee calculation (many examples), plate rules, `ParkingService` and `StayHistoryService` with mocked ports, options validation, error catalogue and exception middleware. No database needed. |
| `tests/ParkingGarage.IntegrationTests` | xUnit with `WebApplicationFactory` and a real PostgreSQL started by Testcontainers. All endpoints including paging, filtering and sorting of the history, error responses, fees stored in the database, concurrent requests and the Swagger document. **Docker must be running.** |
| `tests/ParkingGarage.Web.Tests`        | xUnit. The API client of the web page against a stubbed HTTP handler, the query string of the history grid, formatting and settings. |

The clock is replaced by `FakeTimeProvider`, so tests of parking time do not wait. Assertions use the xUnit `Assert` class.

CI (`.github/workflows/ci.yml`) builds, runs all test projects and builds both Docker images on every push and pull request.

## Database migrations

Migrations are in `src/ParkingGarage.Infrastructure/Persistence/Migrations`. The app applies them itself at startup. To add one after changing the model:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> --project src/ParkingGarage.Infrastructure --startup-project src/ParkingGarage.Api --output-dir Persistence/Migrations
```

The database design is described in [docs/database-design.md](docs/database-design.md).
