using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Models.Responses;

namespace MongoDBMinimalAPI.Services.MovieFilter;

public interface IMovieFilterService
{
    Task<ServiceResponse<List<Movie>>> FilterByTitleAsync(string title, int limit);
    Task<ServiceResponse<List<Movie>>> FilterByRatingAsync(decimal rating, ComparisonClass comparison, int limit);
    Task<ServiceResponse<List<Movie>>> FilterByRatingRangeAsync(decimal? from, decimal? to, int limit);
    Task<ServiceResponse<List<Movie>>> FilterByYearRangeAsync(int? from, int? to, int limit);
    Task<ServiceResponse<List<Movie>>> SearchQueryAsync(FilterRequest searchQuery, int limit);
}