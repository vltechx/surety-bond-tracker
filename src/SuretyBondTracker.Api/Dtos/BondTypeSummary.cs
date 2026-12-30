using Microsoft.EntityFrameworkCore;

namespace SuretyBondTracker.Api.Dtos;

/// <summary>One row from usp_BondSummaryByType. Property names must match the procedure's column names.</summary>
public record BondTypeSummary(
    string Type,
    int BondCount,
    [property: Precision(38, 2)] decimal TotalPremium); // SQL Server's type for SUM of decimal(18,2)
