# Tuning the expiring-bonds query

200,000 bonds, 500 principals, SQL Server 2022 in Docker. `measure.sh` measures the current state.
`try-indexes.sh` compares the options below; run it before the `AddExpiringBondsIndex` migration.

| Index on `Bonds` | How `Bonds` is read | Logical reads (`Bonds`) | Elapsed (ms) | Index size (MB) |
|---|---|---|---|---|
| None (before) | Clustered Index Scan (whole table) | 3,429 | 32 | 0 |
| 1. ExpiryDate only |  |  |  |  |
| 2. Status, ExpiryDate |  |  |  |  |
| 3. ExpiryDate, Status |  |  |  |  |
| 4. Status, ExpiryDate + all columns |  |  |  |  |
| 5. Filtered: ExpiryDate + all columns |  |  |  |  |
