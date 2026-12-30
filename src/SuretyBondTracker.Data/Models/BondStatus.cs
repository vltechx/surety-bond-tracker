using System.Text.Json.Serialization;

namespace SuretyBondTracker.Data.Models;

[JsonConverter(typeof(JsonStringEnumConverter<BondStatus>))]
public enum BondStatus
{
    Active,
    Expiring,
    Expired,
    Cancelled
}
