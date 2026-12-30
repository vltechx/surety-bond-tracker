#!/bin/sh
# Tries several indexes on Bonds in the tuning database, one at a time, and prints the cost of each.
cd "$(dirname "$0")/../.." || exit 1

query() {
  docker compose exec -T sqlserver sh -c \
    '/opt/mssql-tools18/bin/sqlcmd -C -b -I -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -d SuretyBondTracker_Tuning -W -h -1 -Q "$0"' \
    "SET NOCOUNT ON; $1"
}

drop_trial_index() { query "DROP INDEX IF EXISTS IX_Trial ON dbo.Bonds"; }
trap drop_trial_index EXIT

try_index() {
  drop_trial_index
  query "CREATE INDEX IX_Trial ON dbo.Bonds $2" || exit 1
  result=$(sql/tuning/measure.sh) || { echo "$result"; exit 1; }
  size=$(query "SELECT CAST(SUM(used_page_count) * 8 / 1024.0 AS decimal(9, 1)) FROM sys.dm_db_partition_stats s
    JOIN sys.indexes i ON i.object_id = s.object_id AND i.index_id = s.index_id WHERE i.name = 'IX_Trial'")

  echo "== $1"
  echo "$result" | grep -E "'Bonds'|CPU time"
  echo "$result" | grep -oE '(Clustered )?Index (Scan|Seek)\(OBJECT:\(\[Bonds\]\.\[[A-Za-z_]+\]' | sed -E 's/\(OBJECT:\(\[Bonds\]\.\[/ on /; s/\]$//; s/^/  /'
  echo "  Index size: $size MB"
  echo
}

columns="BondNumber, Type, PrincipalId, Obligee, BondAmount, Premium, EffectiveDate"

try_index "1. ExpiryDate only" "(ExpiryDate)"
try_index "2. Status, ExpiryDate" "(Status, ExpiryDate)"
try_index "3. ExpiryDate, Status" "(ExpiryDate, Status)"
try_index "4. Status, ExpiryDate + all columns" "(Status, ExpiryDate) INCLUDE ($columns)"
try_index "5. Filtered: ExpiryDate + all columns" \
  "(ExpiryDate) INCLUDE ($columns, Status) WHERE Status IN (N'Active', N'Expiring')"
