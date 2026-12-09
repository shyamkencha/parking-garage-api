# Decisions

The long version, with alternatives and known limits, is in [docs/design-notes.md](docs/design-notes.md).

## What I decided
- **Fee.** The free 30 minutes are deducted first, then every started hour costs 2 euro. The 15 euro cap applies per period of 24 hours parked, counted from entry, not per calendar day. So 61 minutes cost 2 euro and 25 hours cost 17 euro. Tariff and capacity are configuration.
- **Plates** are normalized (upper case, no spaces or hyphens), so `ab-123 c` and `AB123C` are the same car.
- **Concurrency.** Entries and exits run in a transaction with a PostgreSQL advisory lock, so two cars cannot take the last space. A partial unique index also guarantees one open stay per plate.
- **Data.** Times are UTC. The fee is stored at exit, so a tariff change never rewrites history.
- **Errors.** One JSON shape with a stable numeric code per rule (2001 garage full, 2002 already inside, 2003 not inside).
- **Structure.** Domain, Application, Infrastructure and Api. The rules are unit tested without a database, the integration tests use a real PostgreSQL.
- **Extras.** A paged `GET /stays` for large histories, a small Blazor page, and health endpoints.

## What I would improve
- Idempotency keys, so a gate can retry safely.
- Keyset paging and a trigram index for plate search when the history is large.
- Authentication, metrics and tracing.

## How I used AI
I used Claude as a coding assistant throughout, for drafts of the code, tests, scripts and documentation. I decided what to build and directed each part: the four layers, the error handling with stable codes, the Swagger documentation in XML files, the health checks, the test data script, the architecture diagrams and the documentation. I required that nothing is hard coded: capacity, tariff, page sizes, the API address and the intervals are all configuration. I reviewed the code, the documentation and the database design myself, and ran the tests, the Docker setup and the queries before keeping anything.

**One suggestion I changed.** A worked example for a 61 minute stay was wrong. I checked it against the brief and wrote the rule down: the free 30 minutes are deducted first, so 61 minutes cost 2 euro. The other reading, which would charge 4 euro, is described in the design notes and rejected, because it charges for the free minutes.

I also asked for the structure myself: a first proposal had two projects, and I chose four layers so the rules can be unit tested without a database.

The AI never committed or pushed anything. I made every commit myself, after reviewing the changes, and I tested the behaviour by hand against the rules in the brief to make sure the code does what was asked.
