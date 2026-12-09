# Performance testing of the history endpoint

`GET /stays` reads the history, which grows for ever. To see how it behaves with a lot of data, fill the table with test data and measure. The scripts are in the `scripts` folder and use the PostgreSQL container of `docker-compose.yml`.

## 1. Start the database and the API

```bash
docker compose up -d db
dotnet run --project src/ParkingGarage.Api     # or F5 in VS Code
```

The API applies the migrations at startup, so the table exists after the first start.

## 2. Create the test data

PowerShell (Windows):

```powershell
./scripts/seed-stays.ps1 -Count 1000000 -Reset
```

Bash (Linux, macOS, Git Bash):

```bash
./scripts/seed-stays.sh --count 1000000 --reset
```

| Option (PowerShell / Bash) | Meaning                                                    | Default |
|----------------------------|------------------------------------------------------------|---------|
| `-Count` / `--count`       | Finished stays to create                                   | 100000  |
| `-Inside` / `--inside`     | Cars that are inside now. Keep it at or below `Garage:Capacity`. | 20 |
| `-Days` / `--days`         | The stays are spread over this many days back from now     | 365     |
| `-Seed` / `--seed`         | Number from -1 to 1. The same seed gives the same data.    | 0.42    |
| `-Reset` / `--reset`       | Deletes **all** existing stays first                       | off     |

Without `-Reset` the new rows are added to the existing ones. The script prints a summary at the end: the number of stays, how many are inside, the oldest and newest entry and the size of the table with its indexes.

One million rows takes seconds to a few tens of seconds to create. To use another database, run `scripts/seed-stays.sql` yourself with `psql`, passing the settings as `-v count=1000000 -v reset=1`.

### What the data looks like

- **Plates**: random, two letters, three digits and a letter, for example `KQ482M`. A plate can come back many times, as in real life. Cars that are inside have the plates `IN0001`, `IN0002` and so on, because a plate can only be inside once.
- **Parking time**: 15% under the free 30 minutes, 70% between 31 minutes and 4 hours, 12% up to 24 hours and 3% between 1 and 3 days. This gives a realistic mix of free, normal, capped and multi-day fees.
- **Entry times**: spread evenly over the chosen number of days. Every finished stay ended before now.
- **Fees**: calculated in the script with the rules of the API: the free minutes once, every started hour per period of 24 hours, the daily cap. The tariff comes from the `free_minutes`, `hourly_rate` and `daily_cap` variables of the script, which default to the values of `appsettings.json`. If you change `Garage:Tariff`, pass the same values (`-v hourly_rate=3.00`).
- **Ids** are random UUIDs, the rest of the columns follow the constraints of the table, so the data can be read by the API like any other.

The script ends with `ANALYZE`, so PostgreSQL has up to date statistics and chooses good query plans.

## 3. Measure the endpoint

Repeat every request a few times. The first call after the start of the API is slower because of warm-up. `time_total` is in seconds.

```bash
curl -s -o /dev/null -w "%{time_total}\n" "http://localhost:5080/stays"
```

PowerShell:

```powershell
(Measure-Command { Invoke-RestMethod "http://localhost:5080/stays" | Out-Null }).TotalMilliseconds
```

| Scenario | Request |
|----------|---------|
| First page | `/stays?page=1&pageSize=25` |
| Largest page | `/stays?page=1&pageSize=100` |
| Page in the middle | `/stays?page=20000&pageSize=25` |
| Deep page (near the end) | `/stays?page=39000&pageSize=25` |
| Status and dates | `/stays?status=Left&from=2026-06-01T00:00:00Z&to=2026-06-30T23:59:59Z` |
| Plate search | `/stays?licensePlate=AB1` |
| Sorted by fee | `/stays?sortBy=Fee&sortDirection=Descending` |
| Sorted by plate | `/stays?sortBy=LicensePlate&sortDirection=Ascending` |
| Too large a page | `/stays?pageSize=5000` (rejected with error 2004, no database work) |

With one million rows and `pageSize=25` the last page number is `40000`. The response contains `totalCount` and `totalPages`, use them to pick the pages.

You can also use the web page at http://localhost:5090. Its history grid shows the page, the filters and the sorting. The pager shows five page numbers at a time, so it stays usable with thousands of pages.

## 4. Look at the query plans

```powershell
./scripts/explain-history.ps1
```

```bash
./scripts/explain-history.sh
```

The script runs `EXPLAIN (ANALYZE, BUFFERS)` for the queries behind the endpoint and prints the plan and the real time of each. These are the points to look at:

- **First page, newest first**: reads the index `ix_parking_stays_entered_at` backwards and stops after the first rows, so it stays fast however large the table is.
- **Status and dates**: the same index serves the date range, so a narrow range is as fast as the first page.
- **Deep page** (`OFFSET 500000`): PostgreSQL still reads and throws away all the skipped rows, so the time grows with the page number. This is the known cost of page-number paging. The remedy is keyset paging, see *Large data: paging* in [design-notes.md](design-notes.md).
- **Total count**: every request counts the matching rows to return `totalCount`. This reads the whole table, so it takes longer as the table grows. It is the price of showing page numbers.
- **Plate search**: a "contains" search cannot use a normal index. PostgreSQL walks the rows newest first and filters them, which is quick when many plates match and slow when few do. A trigram index (`pg_trgm`) would fix that if it ever matters.
- **Sorted by fee or plate**: there is no index for these fields, so PostgreSQL reads the whole table to find the top rows. Add an index on a field when users sort by it often.

### Example result

One test run on PostgreSQL 16 with 1,000,020 rows on a small virtual machine. Your numbers will differ, compare the shape and not the values.

| Query                         | Execution time | Plan                                                  |
|-------------------------------|---------------:|-------------------------------------------------------|
| First page, newest first      |        0.2 ms  | index scan backwards, stops after 26 rows             |
| Status and 30 day range       |        0.1 ms  | index scan backwards                                  |
| Deep page, `OFFSET 500000`    |        405 ms  | index scan backwards over 500,026 rows                |
| Plate contains `AB1`          |        114 ms  | index scan backwards, 216,424 rows filtered out       |
| Sorted by fee, highest first  |         94 ms  | parallel table scan with a top-N sort                 |
| Total count                   |         70 ms  | parallel table scan                                   |

To see the SQL that Entity Framework really runs, start the API with the command log on and read the console:

```powershell
$env:Serilog__MinimumLevel__Override__Microsoft.EntityFrameworkCore.Database.Command = "Information"
dotnet run --project src/ParkingGarage.Api
```

## 5. Clean up

To go back to an empty history:

```bash
./scripts/seed-stays.sh --count 0 --inside 0 --reset
```

`docker compose down -v` removes the container and all the data.
