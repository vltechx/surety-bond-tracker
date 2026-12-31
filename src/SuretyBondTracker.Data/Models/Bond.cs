namespace SuretyBondTracker.Data.Models;

public class Bond
{
    /// <summary>A bond counts as expiring when it expires within this many days.</summary>
    public const int ExpiringWindowDays = 30;

    public int Id { get; set; }

    public required string BondNumber { get; set; }

    public BondType Type { get; set; }

    public int PrincipalId { get; set; }

    public Principal? Principal { get; set; }

    /// <summary>The party the bond protects, such as a city or project owner.</summary>
    public required string Obligee { get; set; }

    public decimal BondAmount { get; set; }

    public decimal Premium { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public BondStatus Status { get; set; } = BondStatus.Active;
}
