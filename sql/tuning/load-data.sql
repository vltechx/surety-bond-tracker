-- Fills SuretyBondTracker_Tuning with 500 principals and 200,000 made-up bonds.
-- Expiry dates run from 9 years ago to 1 year ahead, so most bonds are already expired.
SET NOCOUNT ON;

IF DB_NAME() <> N'SuretyBondTracker_Tuning'
    THROW 50000, 'Run this only in SuretyBondTracker_Tuning.', 1;
IF EXISTS (SELECT 1 FROM dbo.Bonds)
    THROW 50001, 'The tuning data is already loaded.', 1;

INSERT INTO dbo.Principals (Name, State, ApprovedLimit)
SELECT CONCAT('Contractor ', value), CHOOSE(value % 5 + 1, 'MA', 'TX', 'CO', 'OH', 'NY'), 10000000
FROM GENERATE_SERIES(1, 500);

DECLARE @today date = CAST(GETUTCDATE() AS date);

INSERT INTO dbo.Bonds
    (BondNumber, Type, PrincipalId, Obligee, BondAmount, Premium, EffectiveDate, ExpiryDate, Status)
SELECT
    CONCAT('TUNE-', n.value),
    CHOOSE(n.value % 3 + 1, 'Bid', 'Performance', 'Payment'),
    p.MinId + n.value % 500,
    CONCAT('Obligee ', n.value % 1000),
    a.Amount,
    a.Amount * 0.015,
    DATEADD(year, -1, e.ExpiryDate),
    e.ExpiryDate,
    CASE
        WHEN h.StatusHash % 20 = 0 THEN 'Cancelled'
        WHEN e.ExpiryDate < @today THEN 'Expired'
        ELSE 'Active'
    END
FROM GENERATE_SERIES(1, 200000) AS n
CROSS JOIN (SELECT MIN(Id) AS MinId FROM dbo.Principals) AS p
-- Hashing the row number spreads values out randomly, but gives the same result every time.
CROSS APPLY (SELECT
    CAST(CAST(HASHBYTES('SHA2_256', CONCAT('date', n.value)) AS binary(3)) AS int) AS DateHash,
    CAST(CAST(HASHBYTES('SHA2_256', CONCAT('status', n.value)) AS binary(3)) AS int) AS StatusHash) AS h
CROSS APPLY (SELECT DATEADD(day, h.DateHash % 3650 - 3285, @today) AS ExpiryDate) AS e
CROSS APPLY (SELECT CAST((h.StatusHash % 900 + 100) * 1000 AS decimal(18, 2)) AS Amount) AS a;

UPDATE STATISTICS dbo.Bonds WITH FULLSCAN;

SELECT Status, COUNT(*) AS Bonds FROM dbo.Bonds GROUP BY Status ORDER BY Status;
