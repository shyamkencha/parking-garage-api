-- Fills parking_stays with test data, to try the history endpoint with a lot of rows.
-- Run it with scripts/seed-stays.ps1 or scripts/seed-stays.sh, see docs/performance-testing.md.
--
-- Settings (psql variables, all optional):
--   count          finished stays to create                      default 100000
--   inside         cars that are inside now, keep <= capacity    default 20
--   days           how far back the stays are spread, in days    default 365
--   reset          1 removes ALL existing stays first            default 0
--   seed           number between -1 and 1, same seed = same data   default 0.42
--   free_minutes, hourly_rate, daily_cap   the tariff used for the fees, same as Garage:Tariff

\set ON_ERROR_STOP on

\if :{?count}
\else
  \set count 100000
\endif
\if :{?inside}
\else
  \set inside 20
\endif
\if :{?days}
\else
  \set days 365
\endif
\if :{?reset}
\else
  \set reset 0
\endif
\if :{?seed}
\else
  \set seed 0.42
\endif
\if :{?free_minutes}
\else
  \set free_minutes 30
\endif
\if :{?hourly_rate}
\else
  \set hourly_rate 2.00
\endif
\if :{?daily_cap}
\else
  \set daily_cap 15.00
\endif

BEGIN;

\if :reset
  TRUNCATE TABLE parking_stays;
\endif

SELECT setseed(:seed);

-- Finished stays. The parking time is a mix of short visits (15%), normal visits up to 4 hours (70%),
-- visits up to 24 hours (12%) and visits of 1 to 3 days (3%). Every stay ended before now.
-- The fee follows the tariff of the API: free minutes once, started hours per period of 24 hours, daily cap.
INSERT INTO parking_stays (id, license_plate, entered_at, left_at, fee)
SELECT
    gen_random_uuid(),
    s.license_plate,
    s.entered_at,
    s.entered_at + make_interval(mins => s.minutes),
    f.fee
FROM (
    SELECT
        m.license_plate,
        m.minutes,
        date_trunc('second', now() - random() * (:days * interval '1 day') - make_interval(mins => m.minutes)) AS entered_at
    FROM (
        SELECT
            chr(65 + floor(random() * 26)::int)
                || chr(65 + floor(random() * 26)::int)
                || lpad(floor(random() * 1000)::int::text, 3, '0')
                || chr(65 + floor(random() * 26)::int) AS license_plate,
            CASE
                WHEN r.value < 0.15 THEN 5 + floor(random() * 25)::int
                WHEN r.value < 0.85 THEN 31 + floor(random() * 210)::int
                WHEN r.value < 0.97 THEN 241 + floor(random() * 1200)::int
                ELSE 1441 + floor(random() * 2880)::int
            END AS minutes
        FROM generate_series(1, :count) AS g
        CROSS JOIN LATERAL (SELECT random() AS value WHERE g IS NOT NULL) AS r
    ) AS m
) AS s
CROSS JOIN LATERAL (
    SELECT COALESCE(SUM(
        LEAST(
            :daily_cap::numeric,
            CEIL(GREATEST(LEAST(s.minutes, (p + 1) * 1440) - GREATEST(p * 1440, :free_minutes), 0)::numeric / 60)
                * :hourly_rate::numeric)), 0)::numeric(10, 2) AS fee
    FROM generate_series(0, CEIL(s.minutes / 1440.0)::int - 1) AS p
) AS f;

-- Cars that are inside now, with plates IN0001, IN0002, ... A plate that is already inside is skipped.
INSERT INTO parking_stays (id, license_plate, entered_at, left_at, fee)
SELECT
    gen_random_uuid(),
    'IN' || lpad(g::text, 4, '0'),
    date_trunc('second', now() - random() * interval '8 hours'),
    NULL,
    NULL
FROM generate_series(1, :inside) AS g
ON CONFLICT (license_plate) WHERE left_at IS NULL DO NOTHING;

COMMIT;

ANALYZE parking_stays;

SELECT
    count(*)                                  AS total_stays,
    count(*) FILTER (WHERE left_at IS NULL)   AS inside_now,
    min(entered_at)                           AS oldest_entry,
    max(entered_at)                           AS newest_entry,
    pg_size_pretty(pg_total_relation_size('parking_stays')) AS table_and_index_size
FROM parking_stays;
