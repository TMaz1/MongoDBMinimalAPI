namespace MongoDBMinimalAPI.Models.YearlyRatingStats;

public class RatingYearGeneralStats {
    public int? TotalNumberOfMovies { get; set; }
    public decimal? AverageRating { get; set; }
    public decimal? MinimumRating { get; set; }
    public decimal? MaximumRating { get; set; }
}