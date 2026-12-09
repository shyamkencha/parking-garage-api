# Decisions

## Architecture
- Four layers: `Domain` (rules, no dependencies), `Application` (use cases and ports), `Infrastructure` (EF Core, PostgreSQL), `Api` (controllers, Swagger, wiring). Dependencies point inwards.
- Entries and exits go through one `ParkingService`. The repository and the unit of work are small ports defined in `Application`, so the rules can be unit tested without a database.

## Fee calculation
The brief says: the first 30 minutes are free, after that 2 euro per started hour, at most 15 euro per 24 hours. I implemented it literally:

1. Subtract the 30 free minutes from the parked time. Nothing left means the fee is 0.
2. Count the rest in started hours, rounding up. Each started hour costs 2 euro.
3. The stay is cut into consecutive periods of 24 hours, counted from entry. Each period costs at most 15 euro.

Time is measured exactly, so 30 minutes and 1 second is already charged. Tariff values (free minutes, hourly rate, cap), capacity and currency are configuration, not constants.

| Parked          | Time that is charged | Started hours | Fee    |
|-----------------|----------------------|---------------|--------|
| 20 min          | none                 | 0             | 0      |
| 30 min          | none                 | 0             | 0      |
| 30 min 1 s      | 1 s                  | 1             | 2      |
| 31 min          | 1 min                | 1             | 2      |
| 35 / 37 / 45 min| 5 / 7 / 15 min       | 1             | 2      |
| 60 min          | 30 min               | 1             | 2      |
| 61 min          | 31 min               | 1             | 2      |
| 90 min          | 60 min               | 1             | 2      |
| 91 min          | 61 min               | 2             | 4      |
| 2 h 25 min      | 1 h 55 min           | 2             | 4      |
| 3 h 30 min      | 3 h                  | 3             | 6      |
| 7 h 30 min      | 7 h                  | 7             | 14     |
| 7 h 31 min      | 7 h 1 min            | 8 (16)        | 15 (capped) |
| 24 h            | 23 h 30 min          | 24 (48)       | 15 (capped) |
| 24 h 1 min      | 15 for the first 24 h, 1 min in the next period | | 17 |
| 25 h            | 15 for the first 24 h, 1 h in the next period   | | 17 |
| 48 h            | two full periods     |               | 30     |

Choices I made where the brief is open:
- **Free time is deducted before counting hours.** "After that" means after the first 30 minutes, so the first started hour begins at minute 31. A stay of 61 to 90 minutes therefore costs 2 euro. The other reading (count started hours of the whole stay as soon as it is longer than 30 minutes) would charge 4 euro for 61 minutes. I rejected it because it charges for the free minutes.
- **One minute over the free time costs a full hour.** That is what "per started hour" means.
- **"Maximum 15 euro per 24 hours" is per period of 24 hours parked, counted from entry**, not per calendar day. A stay of 25 hours costs 15 + 2 = 17 euro. A new period starts exactly 24 hours after entry.
- The free minutes apply once, at the start of the stay, not again in every 24-hour period.

## Rules and errors
- License plates are trimmed, upper-cased and stripped of spaces and hyphens, so `ab-123 c` and `AB123C` are the same car. Only letters and digits are accepted, 2 to 12 characters.
- Every error has a stable numeric code (1xxx generic, 2xxx parking rules) and the same JSON body: name, status code, internal code, short message, detailed message and a trace id. Clients act on the code, the texts can change.
- Business errors are exceptions that carry their code. One middleware turns them into responses, so controllers and services contain no error formatting.
- The texts live in a JSON catalog, not in the code. The catalog is validated at startup: a code without a text stops the application.
- An invalid plate is 400, a car that leaves but is not inside is 404, a full garage or a duplicate plate is 409. Unexpected exceptions are logged with their stack trace, the client only sees code 1001 and a trace id.
- I did not use RFC 9457 problem details, because a stable numeric code is easier for clients to act on than a URL.

## Data
- One table, `parking_stays`. A car is inside while `left_at` is empty. See `docs/database-design.md`.
- Money is `decimal` in C# and `numeric(10,2)` in PostgreSQL. The fee is stored at exit, so a later tariff change does not change history.
- Times are stored as UTC `timestamptz`, returned as UTC with a `Z`, and durations are always calculated from UTC values.
- A partial unique index guarantees one open stay per plate. The capacity limit cannot be a constraint, so entries and exits take a PostgreSQL advisory lock inside a transaction.

## Operations
- Logging with Serilog, fully configured from configuration. Readable text in Development, JSON lines in Production.
- Configuration is validated at startup, the app does not start with a wrong tariff or capacity.
- Migrations are applied at startup to make `docker compose up` a one-command start. In a real deployment I would run migrations as a separate step.
- Swagger is enabled in every environment so the API is easy to try.

## Testing
- Unit and integration tests are separate projects, so the fast tests can run alone and the slow ones need only Docker.
- Unit tests use xUnit and Moq. The service is tested with a mocked repository and unit of work, and the fee calculation with a table of examples that matches the table above.
- Integration tests run the real API against a real PostgreSQL (Testcontainers). An in-memory database would not prove the partial unique index, the numeric type, the UTC timestamps or the advisory lock.
- The concurrency tests send many requests at once and check that capacity and the one-open-stay-per-plate rule always hold.
- Time is injected as `TimeProvider`, tests use `FakeTimeProvider`, so a 25 hour stay takes no time to test.
- CI builds, runs both test projects and builds the Docker image.

## What I would improve with more time
- Show times in the garage's local time zone next to UTC.
- Authentication for the gate and for the status endpoint.
- Health checks, metrics and tracing.
- Idempotency keys for entries and exits, to make gate retries safe.
- Tariff rules by time of day, and a lost-ticket case.
- A small UI for the status page.
