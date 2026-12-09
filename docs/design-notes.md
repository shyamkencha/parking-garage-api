# Design notes

The long version of [DECISIONS.md](../DECISIONS.md): every decision with its reasoning, the alternatives I considered and the limits I know about.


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
- Two health endpoints: `/health/live` only says the process runs, `/health/ready` also checks the database with a 3 second limit. They are separate so an orchestrator can restart a dead process without restarting it just because the database is down. I used the built-in ASP.NET Core health checks with one small custom check, no extra packages. Health requests are logged at the most detailed level so polling does not fill the log.
- The web page polls `/health/ready`, shows when the API is down, disables the gate and reloads by itself when the API returns. A `503` from the API is an answer, not a failure of the client, so the page can show which check failed.

## Large data: paging
- `GET /stays` shows the whole history. `/status` is not paged on purpose: it can never be larger than the capacity of the garage. The history grows for ever, so it is read page by page.
- The page size has a default and a maximum, both configuration (`StayHistory`). A caller cannot ask for everything at once, so one request cannot overload the database or the network.
- Paging is by page number with the total count in the response. That fits a grid with page numbers, sorting and jumping to a page. The cost is that `OFFSET` gets slower on very deep pages, because the database still reads the skipped rows.
- If the history becomes very large, the next step is keyset (cursor) paging on `(entered_at, id)`: "give me the 25 rows after this one". It stays fast on any depth but cannot jump to page N, so the grid would change to next and previous. I chose page numbers because the history of one garage is small and a grid with page numbers is more useful.
- Sorting is limited to a fixed list of fields, never a column name from the caller. Rows with equal values are ordered by id, so no row is skipped or shown twice between pages.
- The query is a read-only projection (`AsNoTracking`, only the needed columns) behind its own port, `IParkingStayQueries`. Reading lists and changing data are separate paths, so each can change without disturbing the other.
- `entered_at` has an index. A "contains" filter on the plate cannot use a normal index. For a garage this is fine, and it would be a trigram index if the table became large.
- The behaviour with a lot of data is shown, not only claimed: `scripts/seed-stays.sql` creates any number of realistic stays in SQL, with fees that follow the tariff of the API, and `scripts/explain-history.sql` prints the query plans. See `docs/performance-testing.md`.
- Out-of-range values (page 0, page size above the maximum, `from` after `to`) are rejected with error code 2004. A page after the last one is not an error, it is an empty list.

## User interface
- A Blazor Web App with server rendering, in its own project. It talks to the API only over HTTP, through a typed client, and has its own small copy of the response models. The two projects can be changed, built and deployed separately, and the API stays the only owner of the rules.
- Blazor Server instead of WebAssembly: no CORS setup and no second hosting model for a single page. The pages are not pre-rendered, so the data is loaded once.
- API errors are shown with the message and the code of the API, and a stopped API gives a clear message instead of a crash.
- Times are shown in UTC and say so, as the API returns UTC. Showing the browser's time zone would need extra code in the browser.
- No component library. The page is one stylesheet, so there is nothing to download and nothing to keep up to date.

## Testing
- Unit and integration tests are separate projects, so the fast tests can run alone and the slow ones need only Docker.
- Unit tests use xUnit and Moq. The service is tested with a mocked repository and unit of work, and the fee calculation with a table of examples that matches the table above.
- Integration tests run the real API against a real PostgreSQL (Testcontainers). An in-memory database would not prove the partial unique index, the numeric type, the UTC timestamps or the advisory lock.
- The concurrency tests send many requests at once and check that capacity and the one-open-stay-per-plate rule always hold.
- Time is injected as `TimeProvider`, tests use `FakeTimeProvider`, so a 25 hour stay takes no time to test.
- The web client is tested against a stubbed HTTP handler, including a stopped API, a timeout and answers that are not JSON. The Razor components are not tested separately, they only show data.
- CI builds, runs all test projects and builds both Docker images.

## Alternatives I considered
- **Concurrency.** Options were `SERIALIZABLE` transactions with retries, a `SELECT ... FOR UPDATE` on a dedicated row, or an advisory lock. I took the advisory lock: no extra table, no retry loop, and it is released with the transaction even if the process dies. The price is that all entries and exits run one after the other. For one garage that is a few milliseconds each. With several garages the lock key would include the garage id.
- **Duplicate plates.** The service checks first, and a partial unique index (`left_at IS NULL`) is the last line of defence. The check gives a clear error, the index guarantees the rule if the code is ever wrong or bypassed.
- **Fee storage.** I could have calculated the fee on every read. I store it at exit instead, because a tariff change must not rewrite what a customer was already charged.
- **Four projects instead of two.** For this size two projects would be less code. I kept the layers so the rules and the use cases run in unit tests without a database or a web host, and so it is clear where each kind of code belongs. The cost is more files and some mapping.
- **Page numbers instead of keyset paging.** Page numbers match a grid with sorting and jumping. Keyset paging is faster on deep pages but cannot jump. See *Large data: paging*.
- **Numeric error codes instead of problem details (RFC 9457).** A stable number is easier to act on than a URL, and the catalogue is checked at startup.
- **Real PostgreSQL in tests instead of the EF in-memory provider.** The rules that matter (unique index, numeric type, UTC, lock) only exist in the real database.
- **Polling the health endpoint from the web page instead of a push channel.** One request every few seconds is enough to react to an outage, and it needs no extra moving parts.

## Known limits
- The lock is global, so the system assumes one garage.
- The history search by plate text ("contains") scans rows. Fine for a small table, see the performance guide for the numbers.
- No authentication on any endpoint.
- Times are shown in UTC only.
- The health check proves the database accepts a connection. It does not prove migrations are applied or that queries are fast.
- Entries and exits are not idempotent: a gate that retries a request after a timeout gets an error for the second call, not the first answer again.

## What I would improve with more time
- Show times in the garage's local time zone next to UTC.
- Authentication for the gate and for the status endpoint.
- Metrics and tracing.
- Idempotency keys for entries and exits, to make gate retries safe.
- Tariff rules by time of day, and a lost-ticket case.
- Keyset paging for the history, and a trigram index for plate search, when the table is large.
- Live updates in the UI (SignalR) instead of the refresh button.
- Tests of the Razor components with bUnit, and a browser test of the main flow.
