using System.Text.Json.Serialization;

namespace SuretyBondTracker.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<BondType>))]
public enum BondType
{
    Bid,
    Performance,
    Payment
}
