using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Dtos;

public record BondResponse(
    int Id,
    string BondNumber,
    BondType Type,
    int PrincipalId,
    string PrincipalName,
    string Obligee,
    decimal BondAmount,
    decimal Premium,
    DateOnly EffectiveDate,
    DateOnly ExpiryDate,
    BondStatus Status);
