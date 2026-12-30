#!/bin/sh
# Runs expiring-bonds.sql in the tuning database and prints only the numbers and the execution plan.
cd "$(dirname "$0")/../.." || exit 1

out=$(docker compose exec -T sqlserver sh -c \
  '/opt/mssql-tools18/bin/sqlcmd -C -b -I -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -d SuretyBondTracker_Tuning -W -s "|"' \
  < sql/tuning/expiring-bonds.sql) || { echo "$out"; exit 1; }

echo "Reads and time"
echo "$out" | awk '/^== MEASURE/ {on=1} /^== PLAN/ {on=0} on' |
  grep -oE "Table '(Bonds|Principals)'\. Scan count [0-9]+, logical reads [0-9]+"
echo "$out" | awk '/^== MEASURE/ {on=1} /^== PLAN/ {on=0} on' |
  grep -oE "CPU time = [0-9]+ ms, +elapsed time = [0-9]+ ms" | tail -1

echo
echo "Plan: actual rows | times run | step (read from the most indented line up)"
echo "$out" | awk '/^== PLAN/ {on=1} on' | grep -E '^[0-9]+\|[0-9]+\| *\|--' |
  sed -E 's/(\|--[^|]*)\|.*/\1/; s/\[SuretyBondTracker_Tuning\]\.\[dbo\]\.//g' | cut -c1-200
