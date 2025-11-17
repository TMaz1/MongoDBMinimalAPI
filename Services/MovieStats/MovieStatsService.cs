using MongoDB.Driver;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Responses;
using MongoDBMinimalAPI.Models.YearlyRatingStats;
using MongoDBMinimalAPI.MongoContext;

namespace MongoDBMinimalAPI.Services.MovieStats;

public class MovieStatsService(IMongoContext context) : IMovieStatsService
{
    private readonly IMongoCollection<Movie> _movies = context.Movies;


    // Groups movies by year and counts total movies per year
    public async Task<List<dynamic>> GetMovieCountPerYearAsync()
    {
        var groupedPerYear = await _movies.Aggregate()
            .Group(u => u.Year,
                ac => new
                {
                    Year = ac.Key,
                    TotalMovies = ac.Sum(u => 1)
                })
            .SortByDescending(group => group.TotalMovies)
            .ToListAsync();

        return [.. groupedPerYear.Cast<dynamic>()];
    }


    // Returns general IMDb rating statistics for a specific year
    public async Task<RatingYearGeneralStats?> GetAverageRatingByYearAsync(int year)
    {
        var result = await _movies.Aggregate()
            .Match(e => e.Year == year && e.Imdb != null)
            .Group(e => e.Year, g => new
            {
                g.Key,
                Count = g.Count(),
                Average = g.Average(e => e.Imdb!.Rating),
                minValue = g.Min(e => e.Imdb!.Rating),
                maxValue = g.Max(e => e.Imdb!.Rating),
            })
            .Project(r => new RatingYearGeneralStats
            {
                TotalNumberOfMovies = r.Count,
                AverageRating = r.Average,
                MinimumRating = r.minValue,
                MaximumRating = r.maxValue,
            })
            .FirstOrDefaultAsync();

        return result;
    }


    // // Groups ratings by year and returns counts and associated movies (limited)
    public async Task<List<RatingGroupedStats>> GetGroupedRatingsPerYear(int year, int? limit = null)
    {
        if (year <= 0)
        {
            throw new ArgumentException("Year must be positive.");
        }

        var aggregation = _movies.Aggregate()
            .Match(m => m.Year == year && m.Imdb != null)
            .Group(
                m => m.Imdb!.Rating,
                g => new
                {
                    Rating = g.Key,
                    NumberOfMovies = g.Count(),
                    Movies = g.ToList()
                })
            .Project(g => new RatingGroupedStats
            {
                Rating = g.Rating,
                NumberOfMoviesByRating = g.NumberOfMovies,
                Movies = limit.HasValue ? g.Movies.Take(limit.Value).ToList() : g.Movies
            })
            .SortByDescending(g => g.Rating)
            .ToListAsync();

        return await aggregation;
    }

    public async Task<ServiceResponse<List<RatingGroupedStats>>> GetGroupedRatingsPerYearAsync(int year, int? limit = null)
    {
        var response = new ServiceResponse<List<RatingGroupedStats>>();

        try
        {
            if (year <= 0)
            {
                throw new ArgumentException("Year must be a positive number.");
            }

            var result = await GetGroupedRatingsPerYear(year, limit);

            response.Data = result;
            response.Count = result.Count;
            response.Message = result.Count > 0 ? $"Found {result.Count} grouped rating entries for year {year}." : $"No rating groups found for year {year}.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }


    // Returns all rating statistics for a given year
    public async Task<RatingByYearStats> GetRatingByYearStatsAsync(int year, int? limit = null)
    {
        return new RatingByYearStats
        {
            Year = year,
            PerRatingsStats = await GetGroupedRatingsPerYear(year, limit),
            GeneralStats = await GetAverageRatingByYearAsync(year),
        };
    }
}
