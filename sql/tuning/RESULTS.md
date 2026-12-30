# Tuning the expiring-bonds query

200,000 bonds, 500 principals, SQL Server 2022 in Docker. Run `sql/tuning/measure.sh` to get the numbers.

| Index on `Bonds` | How `Bonds` is read | Logical reads (`Bonds`) | Elapsed (ms) |
|---|---|---|---|
| None (before) |  |  |  |
