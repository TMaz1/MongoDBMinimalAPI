using MongoDB.Bson;

namespace MongoDBMinimalAPI.Models.Requests;

public class MovieRequest {
    public string? Title { get; set; } = null;
    public string? Plot { get; set; } = null;
    public List<string>? Genres { get; set; } = null!;
    public int? Year { get; set; } = null;
    public List<string>? Actors { get; set; } = null;
    public DateTime? Released { get; set; } = null;
    public decimal? Rating { get; set; } = null;
    public int? Votes { get; set; } = null;

    // Map Movie DTO to Movie Model
    public static Movie ToMovie(MovieRequest movieRequest)
    {
        return new Movie
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Title = movieRequest.Title,
            Plot = movieRequest.Plot,
            Genres = movieRequest.Genres ?? [],
            Year = movieRequest.Year,
            Actors = movieRequest.Actors ?? [],
            Released = (movieRequest.Released != null) ? (DateTime)movieRequest.Released : DateTime.Now,
            Imdb = new Imdb
            {
                Rating = (decimal)movieRequest.Rating!,
                Votes = movieRequest.Votes,
            }
        };
    }
}