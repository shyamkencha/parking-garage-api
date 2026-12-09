-- Query plans of the queries behind GET /stays, for a table filled by seed-stays.
-- They match what the API runs for the default sort (newest first), a deep page, a status and date filter,
-- a plate search and the total count. Run it with scripts/explain-history.ps1 or scripts/explain-history.sh.

\echo === Total count (every request runs it) ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT count(*) FROM parking_stays;

\echo === First page, newest first ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT id, license_plate, entered_at, left_at, fee
FROM parking_stays
ORDER BY entered_at DESC, id
LIMIT 25 OFFSET 0;

\echo === Deep page: OFFSET 500000 ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT id, license_plate, entered_at, left_at, fee
FROM parking_stays
ORDER BY entered_at DESC, id
LIMIT 25 OFFSET 500000;

\echo === Status Left and a range of entry times ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT id, license_plate, entered_at, left_at, fee
FROM parking_stays
WHERE left_at IS NOT NULL
  AND entered_at >= now() - interval '30 days'
  AND entered_at <= now()
ORDER BY entered_at DESC, id
LIMIT 25 OFFSET 0;

\echo === Plate contains AB1 ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT id, license_plate, entered_at, left_at, fee
FROM parking_stays
WHERE strpos(license_plate, 'AB1') > 0
ORDER BY entered_at DESC, id
LIMIT 25 OFFSET 0;

\echo === Sorted by fee, highest first ===
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF)
SELECT id, license_plate, entered_at, left_at, fee
FROM parking_stays
ORDER BY fee DESC, id
LIMIT 25 OFFSET 0;
