using System.Text.Json.Serialization;

namespace SuretyBondTracker.Data.Models;

[JsonConverter(typeof(JsonStringEnumConverter<BondType>))]
public enum BondType
{
    Bid,
    Performance,
    Payment
}
