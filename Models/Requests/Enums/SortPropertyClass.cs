using System.Text.Json.Serialization;

namespace MongoDBMinimalAPI.Models.Requests.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SortPropertyClass
{
    Title = 1,
    Plot = 2,
    Year = 3,
    Released = 4,
    Rating = 5
}
