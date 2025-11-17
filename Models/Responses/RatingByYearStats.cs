using MongoDBMinimalAPI.Models.YearlyRatingStats;

namespace MongoDBMinimalAPI.Models.Responses;

public class RatingByYearStats {
    public int? Year { get; set; }
    public List<RatingGroupedStats>? PerRatingsStats { get; set; }
    public RatingYearGeneralStats? GeneralStats { get; set; }
}