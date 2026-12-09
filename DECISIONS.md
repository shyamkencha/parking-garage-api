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
