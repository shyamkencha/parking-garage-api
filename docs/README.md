# Documentation

Everything about the project in one place. Each document has one job, and the facts live in one place only, so this page just tells you where to look.

## Documents

| Document | Read it when you want to know |
|---|---|
| [README.md](../README.md) | How to run the API and the web page, the endpoints, the settings and the tests. Start here to get it running. |
| [architecture.md](architecture.md) | How the solution is split into projects, and what happens on each request (enter, exit, history, health). Has sequence diagrams. |
| [architecture.html](architecture.html) | The same content as a single page you open in a browser: click a layer for details and step through each request flow. |
| [DECISIONS.md](../DECISIONS.md) | The short version: the main decisions and what I would improve. |
| [design-notes.md](design-notes.md) | The long version: fee rule with examples, errors, data, operations, paging, UI, testing, the alternatives I considered and the known limits. |
| [error-codes.md](error-codes.md) | Every error code the API returns, the response format, and how to add a new error. |
| [database-design.md](database-design.md) | The `parking_stays` table, its constraints and indexes, the expected DDL and the reasoning behind them. |
| [performance-testing.md](performance-testing.md) | How to fill the database with a lot of test data, time the history endpoint and read the query plans. |

## Scripts

The scripts in [`scripts/`](../scripts) are used by the performance guide above.

| Script | What it does |
|---|---|
| `seed-stays.ps1`, `seed-stays.sh`, `seed-stays.sql` | Creates test stays (`-Count`, `-Inside`, `-Days`, `-Seed`, `-Reset`). The `.ps1` and `.sh` files are wrappers around the `.sql` file. |
| `explain-history.ps1`, `explain-history.sh`, `explain-history.sql` | Runs `EXPLAIN` on the main history queries so you can see the plans. |

## Where to start

- **Just want to run it:** the root README, section *Quick start*.
- **New to the code:** [architecture.md](architecture.md), then [database-design.md](database-design.md), then the tests in `tests/`.
- **Reviewing the choices:** [DECISIONS.md](../DECISIONS.md) first, then [design-notes.md](design-notes.md) for the reasoning and trade-offs.
- **Debugging an API error:** the `internalCode` in the response is listed in [error-codes.md](error-codes.md).
- **Checking how it behaves with a lot of data:** [performance-testing.md](performance-testing.md).
