namespace MongoDBMinimalAPI.Models.YearlyRatingStats;

public class RatingGroupedStats {
    public decimal? Rating { get; set; }
    public int? NumberOfMoviesByRating { get; set; }
    public List<Movie>? Movies { get; set; }
}