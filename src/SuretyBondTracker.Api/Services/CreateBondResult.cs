using SuretyBondTracker.Api.Dtos;

namespace SuretyBondTracker.Api.Services;

public enum CreateBondError
{
    PrincipalNotFound,
    OverApprovedLimit,
    DuplicateBondNumber
}

/// <summary>Holds either the new bond, or an error with a message.</summary>
public record CreateBondResult
{
    public BondResponse? Bond { get; private init; }

    public CreateBondError? Error { get; private init; }

    public string? Message { get; private init; }

    public static CreateBondResult Success(BondResponse bond) => new() { Bond = bond };

    public static CreateBondResult Failure(CreateBondError error, string message) =>
        new() { Error = error, Message = message };
}
