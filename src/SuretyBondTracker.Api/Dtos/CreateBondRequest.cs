using System.ComponentModel.DataAnnotations;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Dtos;

/// <summary>Status is left out on purpose: the server decides it.</summary>
public record CreateBondRequest : IValidatableObject
{
    [Required, StringLength(30)]
    public required string BondNumber { get; init; }

    [EnumDataType(typeof(BondType))]
    public required BondType Type { get; init; }

    public required int PrincipalId { get; init; }

    [Required, StringLength(200)]
    public required string Obligee { get; init; }

    [Range(0.01, 1_000_000_000)]
    public required decimal BondAmount { get; init; }

    [Range(0, 1_000_000_000)]
    public required decimal Premium { get; init; }

    public required DateOnly EffectiveDate { get; init; }

    public required DateOnly ExpiryDate { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpiryDate <= EffectiveDate)
        {
            yield return new ValidationResult("ExpiryDate must be after EffectiveDate.", [nameof(ExpiryDate)]);
        }
    }
}
