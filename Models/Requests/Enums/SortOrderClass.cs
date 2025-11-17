using System.Text.Json.Serialization;

namespace MongoDBMinimalAPI.Models.Requests.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SortOrderClass
{
    Ascending = 1,
    Descending = -1
}
