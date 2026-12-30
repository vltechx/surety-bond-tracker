using System.Text.Json.Serialization;

namespace SuretyBondTracker.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<BondStatus>))]
public enum BondStatus
{
    Active,
    Expiring,
    Expired,
    Cancelled
}
