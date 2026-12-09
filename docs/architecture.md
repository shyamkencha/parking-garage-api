# Architecture

Short tour of the solution. An interactive version with clickable layers and step-through request flows is in [architecture.html](architecture.html) (open it in a browser). For the reasoning behind the choices see [design-notes.md](design-notes.md) and, in short, [DECISIONS.md](../DECISIONS.md).

## Projects

```mermaid
flowchart LR
    Browser -- SignalR --> Web
    Web -- HTTP/JSON --> Api
    Api --> Application
    Api -. registers .-> Infrastructure
    Infrastructure --> Application
    Infrastructure -- Npgsql --> DB[(PostgreSQL)]
    Application --> Domain
```

| Project | What is in it |
|---|---|
| `ParkingGarage.Domain` | `ParkingStay`, `FeeCalculator`, plate normalizing, domain exceptions and error codes. No dependencies. |
| `ParkingGarage.Application` | `ParkingService`, `StayHistoryService`, the ports (`IParkingStayRepository`, `IParkingStayQueries`, `IUnitOfWork`) and the options classes. |
| `ParkingGarage.Infrastructure` | EF Core `DbContext`, repository, history queries, unit of work, migrations. |
| `ParkingGarage.Api` | Controllers, contracts, error middleware, error catalogue, Swagger, `Program.cs`. |
| `ParkingGarage.Web` | Blazor page. Only talks to the API over HTTP and has its own models, no project reference. |

## Enter a car (`POST /entries`)

```mermaid
sequenceDiagram
    participant C as Client
    participant Ctl as EntriesController
    participant S as ParkingService
    participant U as UnitOfWork
    participant R as Repository
    participant DB as PostgreSQL
    C->>Ctl: POST /entries
    Ctl->>S: EnterAsync(plate)
    S->>S: normalize plate
    S->>U: begin transaction
    U->>DB: BEGIN, pg_advisory_xact_lock
    S->>R: plate already inside? count inside
    R->>DB: SELECT
    S->>S: ParkingStay.Start(plate, now)
    S->>U: save and commit
    U->>DB: INSERT, COMMIT
    S-->>Ctl: EntryResult
    Ctl-->>C: 201 Created
```

Rule violations (invalid plate, garage full, already inside) are thrown as domain exceptions and turned into the error JSON by `ExceptionHandlingMiddleware`.

## Exit a car (`POST /exits`)

```mermaid
sequenceDiagram
    participant C as Client
    participant Ctl as ExitsController
    participant S as ParkingService
    participant F as FeeCalculator
    participant U as UnitOfWork
    participant R as Repository
    participant DB as PostgreSQL
    C->>Ctl: POST /exits
    Ctl->>S: ExitAsync(plate)
    S->>S: normalize plate
    S->>U: begin transaction
    U->>DB: BEGIN, pg_advisory_xact_lock
    S->>R: find open stay
    R->>DB: SELECT
    S->>F: Calculate(parking time)
    F-->>S: fee
    S->>S: stay.Finish(leftAt, fee)
    S->>U: save and commit
    U->>DB: UPDATE, COMMIT
    S-->>Ctl: ExitResult
    Ctl-->>C: 200 OK
```

## History (`GET /stays`)

```mermaid
sequenceDiagram
    participant C as Client
    participant Ctl as StaysController
    participant S as StayHistoryService
    participant Q as ParkingStayQueries
    participant DB as PostgreSQL
    C->>Ctl: GET /stays?page=2&status=Left
    Ctl->>S: SearchAsync(query)
    S->>S: validate, apply page size limits
    S->>Q: SearchAsync(criteria)
    Q->>DB: SELECT count(*)
    Q->>DB: SELECT page (filter, order, offset, limit)
    Q-->>S: rows + total
    S-->>Ctl: StayHistoryPage
    Ctl-->>C: 200 OK
```

Read-only: no lock and no transaction.

## Health (`GET /health/ready`)

```mermaid
sequenceDiagram
    participant W as Web page
    participant H as Health endpoint
    participant D as DatabaseHealthCheck
    participant DB as PostgreSQL
    loop every Ui:HealthCheckIntervalSeconds
        W->>H: GET /health/ready
        H->>D: run checks (3 s limit)
        D->>DB: can connect?
        DB-->>D: yes / no
        D-->>H: Healthy / Unhealthy
        H-->>W: 200 or 503 with JSON
    end
```

`/health/live` runs no checks. The page shows an online or offline dot, disables the gate when the answer is not healthy, and reloads its data when the API comes back.

## Things to know

- **Concurrency.** Entries and exits run in a transaction that first takes `pg_advisory_xact_lock`, so two cars cannot take the last space. The partial unique index on `license_plate` (where `left_at IS NULL`) is the second guard against the same plate twice.
- **Time.** UTC everywhere (`timestamptz`), taken from `TimeProvider` so tests can control it.
- **Fee.** First 30 minutes free (once), then 2 EUR per started hour, max 15 EUR per 24h. All config. Stored at exit.
- **Errors.** Domain exceptions carry a numeric code. The middleware looks it up in `errorCatalog.json`. See [error-codes.md](error-codes.md).
- **Config.** `Garage` and `StayHistory` sections are validated at startup.
- **Paging.** Page size has a default and a max (config). Sort fields are whitelisted, `Id` is the last sort key. See [performance-testing.md](performance-testing.md).
- **Web page.** Blazor Server. The browser never calls the API, the web server does, so no CORS.

## Run and debug

| What | Address |
|---|---|
| Web page | http://localhost:5090 |
| API / Swagger | http://localhost:5080/swagger |
| PostgreSQL | localhost:5432 |

`docker compose up --build` starts everything. In VS Code use the compound `API + Web + database (Docker)`.
