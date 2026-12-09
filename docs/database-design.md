# Database design

PostgreSQL, one table. A car is inside the garage while `left_at` is empty.

```mermaid
erDiagram
    parking_stays {
        uuid id PK
        varchar(12) license_plate "normalized: upper case, no spaces or hyphens"
        timestamptz entered_at "UTC"
        timestamptz left_at "UTC, empty while the car is inside"
        numeric(10_2) fee "charged at exit, empty while the car is inside"
    }
```

## Table `parking_stays`

| Column          | Type            | Null | Notes                                                                |
|-----------------|-----------------|------|----------------------------------------------------------------------|
| `id`            | `uuid`          | no   | Primary key. Time-ordered UUID (version 7) set by the app.           |
| `license_plate` | `varchar(12)`   | no   | Normalized by the application before it is stored.                   |
| `entered_at`    | `timestamptz`   | no   | Always UTC.                                                          |
| `left_at`       | `timestamptz`   | yes  | Empty while the car is inside.                                       |
| `fee`           | `numeric(10,2)` | yes  | Stored at exit, so a later tariff change never alters history.       |

## Constraints and indexes

| Name                                  | Definition                                                      | Purpose                                                                                                          |
|---------------------------------------|-----------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------|
| `pk_parking_stays`                    | primary key on `id`                                             |                                                                                                                  |
| `ix_parking_stays_entered_at` | index on `entered_at` | Serves `GET /stays`, which lists the newest stays first and filters by entry time. PostgreSQL reads it backwards for the descending order. |
| `ux_parking_stays_open_license_plate` | unique index on `license_plate` where `left_at IS NULL`         | The same plate cannot be inside twice, even under concurrent requests. Also serves the "who is inside" queries.  |
| `ck_parking_stays_left_after_entered` | check `left_at IS NULL OR left_at >= entered_at`                | A car cannot leave before it entered.                                                                            |

## Expected DDL

```sql
CREATE TABLE parking_stays (
    id            uuid          NOT NULL,
    license_plate varchar(12)   NOT NULL,
    entered_at    timestamptz   NOT NULL,
    left_at       timestamptz   NULL,
    fee           numeric(10,2) NULL,
    CONSTRAINT pk_parking_stays PRIMARY KEY (id),
    CONSTRAINT ck_parking_stays_left_after_entered
        CHECK (left_at IS NULL OR left_at >= entered_at)
);

CREATE UNIQUE INDEX ux_parking_stays_open_license_plate
    ON parking_stays (license_plate)
    WHERE left_at IS NULL;
```

## What the data looks like

| license_plate | entered_at           | left_at                | fee      |
|---------------|----------------------|------------------------|----------|
| AB123C        | 2026-12-09 08:15:00Z | 2026-12-09 10:40:30Z   | 4.00     |
| XY987Z        | 2026-12-09 09:02:41Z | *(null, still inside)* | *(null)* |
| AB123C        | 2026-12-09 11:30:00Z | *(null, still inside)* | *(null)* |

The same plate appears twice: the first stay is finished, the second is open. Only one open row per plate is allowed.

## Design notes

- **Capacity is configuration, not data.** Free spaces = `Garage:Capacity` minus the number of rows with `left_at IS NULL`.
- **No separate car table.** The case only knows a plate, so a table of cars would add a join and no information.
- **Money is `numeric(10,2)`**, mapped to `decimal` in C#. The PostgreSQL `money` type depends on the server locale and carries no currency.
- **Time is stored as UTC `timestamptz`.** The API returns UTC. Durations are always calculated from UTC values, so daylight saving time cannot change a fee.
- **Capacity check and concurrency.** The unique index protects against a duplicate plate. The capacity limit cannot be expressed as a constraint, so entries and exits run in a transaction that first takes a PostgreSQL advisory lock (`pg_advisory_xact_lock`). The lock is taken by the unit of work in the infrastructure layer.
