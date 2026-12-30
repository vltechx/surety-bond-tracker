-- The exact query EF Core sends for GET /api/reports/expiring-bonds, run with the same parameters.
SET NOCOUNT ON;

DECLARE @sql nvarchar(max) = N'
SELECT [b].[Id], [b].[BondNumber], [b].[Type], [b].[PrincipalId], [p].[Name], [b].[Obligee], [b].[BondAmount], [b].[Premium], [b].[EffectiveDate], [b].[ExpiryDate], [b].[Status]
FROM [Bonds] AS [b]
INNER JOIN [Principals] AS [p] ON [b].[PrincipalId] = [p].[Id]
WHERE [b].[Status] IN (N''Active'', N''Expiring'') AND [b].[ExpiryDate] >= @today AND [b].[ExpiryDate] <= @cutoff
ORDER BY [b].[ExpiryDate], [b].[Id]';
DECLARE @params nvarchar(100) = N'@today date, @cutoff date';
DECLARE @from date = CAST(GETUTCDATE() AS date);
DECLARE @to date = DATEADD(day, 30, @from);

-- First run compiles the plan and loads the data into memory, so the measured run is a fair one.
EXEC sp_executesql @sql, @params, @today = @from, @cutoff = @to;

PRINT '== MEASURE';
SET STATISTICS IO, TIME ON;
EXEC sp_executesql @sql, @params, @today = @from, @cutoff = @to;
SET STATISTICS IO, TIME OFF;

PRINT '== PLAN';
SET STATISTICS PROFILE ON;
EXEC sp_executesql @sql, @params, @today = @from, @cutoff = @to;
SET STATISTICS PROFILE OFF;
