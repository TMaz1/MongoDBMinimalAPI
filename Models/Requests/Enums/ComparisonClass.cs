using System.Text.Json.Serialization;

namespace MongoDBMinimalAPI.Models.Requests.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComparisonClass
{
    Equals = 1,
    GreaterThan = 2,
    GreaterThanEquals = 3,
    LessThan = 4,
    LessThanEquals = 5,
    NotEquals = 6
}
