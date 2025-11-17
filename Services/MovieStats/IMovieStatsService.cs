using MongoDBMinimalAPI.Models.Responses;
using MongoDBMinimalAPI.Models.YearlyRatingStats;

namespace MongoDBMinimalAPI.Services.MovieStats;

public interface IMovieStatsService
{
    Task<List<dynamic>> GetMovieCountPerYearAsync();
    Task<RatingYearGeneralStats?> GetAverageRatingByYearAsync(int year);
    Task<ServiceResponse<List<RatingGroupedStats>>> GetGroupedRatingsPerYearAsync(int year, int? limit = null);
    Task<RatingByYearStats> GetRatingByYearStatsAsync(int year, int? limit = null);
}