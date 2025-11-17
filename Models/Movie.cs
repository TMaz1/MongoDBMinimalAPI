
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDBMinimalAPI.Serialisers;

namespace MongoDBMinimalAPI.Models;

[BsonIgnoreExtraElements]
public class Movie {

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("title")]
    public string? Title { get; set; }

    [BsonElement("plot")]
    public string? Plot { get; set; }

    [BsonElement("genres")]
    public List<string> Genres { get; set; } = null!; 
    
    [BsonElement("year")]
    [BsonSerializer(typeof(CustomIntSerializer))]
    public int? Year { get; set; }

    [BsonElement("cast")]
    public List<string> Actors { get; set; } = null!;

    [BsonElement("released")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime Released { get; set; }

    [BsonElement("imdb")]
    public Imdb? Imdb { get; set; }
}