using System.Globalization;
using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Api.Data;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Api.Models;

namespace SuretyBondTracker.Api.Services;

public class BondService(BondDbContext db)
{
    // An expression rather than a method, so EF Core can turn it into a SQL column list.
    private static readonly Expression<Func<Bond, BondResponse>> ToResponse = b => new BondResponse(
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

    public async Task<IReadOnlyList<BondResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        await db.Bonds
            .OrderBy(b => b.ExpiryDate)
            .ThenBy(b => b.Id)
            .Select(ToResponse)
            .ToListAsync(cancellationToken);

    public async Task<BondResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        await db.Bonds
            .Where(b => b.Id == id)
            .Select(ToResponse)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<CreateBondResult> CreateAsync(CreateBondRequest request, CancellationToken cancellationToken)
    {
        var principal = await db.Principals.FindAsync([request.PrincipalId], cancellationToken);
        if (principal is null)
        {
            return CreateBondResult.Failure(
                CreateBondError.PrincipalNotFound,
                $"Principal {request.PrincipalId} does not exist.");
        }

        if (request.BondAmount > principal.ApprovedLimit)
        {
            return CreateBondResult.Failure(
                CreateBondError.OverApprovedLimit,
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Bond amount {request.BondAmount:N2} exceeds the approved limit of {principal.ApprovedLimit:N2} for {principal.Name}."));
        }

        var bond = new Bond
        {
            BondNumber = request.BondNumber,
            Type = request.Type,
            PrincipalId = principal.Id,
            Obligee = request.Obligee,
            BondAmount = request.BondAmount,
            Premium = request.Premium,
            EffectiveDate = request.EffectiveDate,
            ExpiryDate = request.ExpiryDate,
            Status = BondStatus.Active
        };
        db.Bonds.Add(bond);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsDuplicateKey(ex))
        {
            return CreateBondResult.Failure(
                CreateBondError.DuplicateBondNumber,
                $"Bond number {request.BondNumber} is already in use.");
        }

        var created = await db.Bonds
            .Where(b => b.Id == bond.Id)
            .Select(ToResponse)
            .SingleAsync(cancellationToken);
        return CreateBondResult.Success(created);
    }

    // SQL Server error 2601: duplicate key in a unique index. BondNumber has the only one on this table.
    private static bool IsDuplicateKey(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 };
}
