using MongoDB.Bson.Serialization.Attributes;
using MongoDBMinimalAPI.Serialisers;

namespace MongoDBMinimalAPI.Models;

[BsonIgnoreExtraElements]
public class Imdb {
    [BsonElement("rating")]
    [BsonSerializer(typeof(CustomDecimalSerializer))]
    public decimal Rating { get; set; }

    [BsonElement("votes")]
    [BsonSerializer(typeof(CustomIntSerializer))]
    public int? Votes { get; set; }
}