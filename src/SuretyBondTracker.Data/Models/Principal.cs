namespace SuretyBondTracker.Data.Models;

/// <summary>The contractor who buys the bond.</summary>
public class Principal
{
    public int Id { get; set; }

    public required string Name { get; set; }

    /// <summary>Two-letter US state code.</summary>
    public required string State { get; set; }

    /// <summary>The largest amount allowed for any single bond.</summary>
    public decimal ApprovedLimit { get; set; }

    public ICollection<Bond> Bonds { get; } = [];
}
