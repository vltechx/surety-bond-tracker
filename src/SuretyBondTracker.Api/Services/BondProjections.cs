using System.Linq.Expressions;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Services;

internal static class BondProjections
{
    // An expression rather than a method, so EF Core can turn it into a SQL column list.
    public static readonly Expression<Func<Bond, BondResponse>> ToResponse = b => new BondResponse(
        b.Id,
        b.BondNumber,
        b.Type,
        b.PrincipalId,
        b.Principal!.Name,
        b.Obligee,
        b.BondAmount,
        b.Premium,
        b.EffectiveDate,
        b.ExpiryDate,
        b.Status);
}
