using MongoDB.Driver;
using MongoDBMinimalAPI.Constants;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Models.Responses;
using MongoDBMinimalAPI.Services.BaseMongo;
using MongoDBMinimalAPI.MongoContext;

namespace MongoDBMinimalAPI.Services.MovieFilter;

public class MovieFilterService(IMongoContext context, IBaseMongoService utils) : IMovieFilterService
{
    private readonly IMongoCollection<Movie> _movies = context.Movies;
    private readonly IBaseMongoService _utils = utils;


    // Filters movies by titles containing the given string
    public async Task<ServiceResponse<List<Movie>>> FilterByTitleAsync(string title, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            var filter = Builders<Movie>.Filter.Regex(m => m.Title, new MongoDB.Bson.BsonRegularExpression(title, "i"));
            var results = await _movies.Find(filter).Limit(limit).ToListAsync();
            int count = await _utils.GetCountAsync(filter);

            response.Data = results;
            response.Count = count;
            response.Message = _utils.CreateServiceResponseMsg(count, limit);
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }


    // Filters movies by IMDb rating and comparison operator
    public async Task<ServiceResponse<List<Movie>>> FilterByRatingAsync(decimal rating, ComparisonClass comparison, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            var builder = Builders<Movie>.Filter;

            FilterDefinition<Movie> filter = comparison switch
            {
                ComparisonClass.Equals => builder.Where(m => m.Imdb != null && m.Imdb.Rating == rating),
                ComparisonClass.GreaterThan => builder.Where(m => m.Imdb != null && m.Imdb.Rating > rating),
                ComparisonClass.GreaterThanEquals => builder.Where(m => m.Imdb != null && m.Imdb.Rating >= rating),
                ComparisonClass.LessThan => builder.Where(m => m.Imdb != null && m.Imdb.Rating < rating),
                ComparisonClass.LessThanEquals => builder.Where(m => m.Imdb != null && m.Imdb.Rating <= rating),
                ComparisonClass.NotEquals => builder.Where(m => m.Imdb != null && m.Imdb.Rating != rating),
                _ => builder.Empty
            };

            int count = await _utils.GetCountAsync(filter);

            response.Data = await _movies.Find(filter).Limit(limit).ToListAsync();
            response.Count = count;
            response.Message = _utils.CreateServiceResponseMsg(count, limit);
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }


    // Filters movies within a specific IMDb rating range
    public async Task<ServiceResponse<List<Movie>>> FilterByRatingRangeAsync(decimal? from, decimal? to, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            decimal lower = from ?? 0;
            decimal upper = to ?? 10;

            if (lower > upper)
            {
                throw new ArgumentException($"From value '{lower}' cannot be greater than To value '{upper}'.");
            }

            var builder = Builders<Movie>.Filter;
            var filter = builder.And(
                builder.Ne(x => x.Imdb, null),
                builder.Gte(x => x.Imdb!.Rating, lower),
                builder.Lte(x => x.Imdb!.Rating, upper)
            );

            var results = await _movies.Find(filter).Limit(limit).ToListAsync();
            int count = await _utils.GetCountAsync(filter);

            response.Data = results;
            response.Count = count;
            response.Message = _utils.CreateServiceResponseMsg(count, limit);
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Filters movies released within a specified year range
    public async Task<ServiceResponse<List<Movie>>> FilterByYearRangeAsync(int? from, int? to, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            int lower = from ?? -1;
            int upper = to ?? DateTime.Now.Year + 1;

            if (lower > upper)
            {
                throw new ArgumentException($"From value '{lower}' cannot be greater than To value '{upper}'.");
            }

            var builder = Builders<Movie>.Filter;
            var filter = builder.And(
                builder.Gte(x => x.Year, lower),
                builder.Lte(x => x.Year, upper)
            );

            var results = await _movies.Find(filter).Limit(limit).ToListAsync();
            int count = await _utils.GetCountAsync(filter);

            response.Data = results;
            response.Count = count;
            response.Message = _utils.CreateServiceResponseMsg(count, limit);
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Searches by title, plot, actor, or genre using case insensitive regex
    public async Task<ServiceResponse<List<Movie>>> SearchQueryAsync(FilterRequest searchQuery, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            var builder = Builders<Movie>.Filter;
            var filters = new List<FilterDefinition<Movie>>();

            if (!string.IsNullOrWhiteSpace(searchQuery.Title))
            {
                filters.Add(builder.Regex(m => m.Title, new MongoDB.Bson.BsonRegularExpression(searchQuery.Title, "i")));
            }

            if (!string.IsNullOrWhiteSpace(searchQuery.Plot))
            {
                filters.Add(builder.Regex(m => m.Plot, new MongoDB.Bson.BsonRegularExpression(searchQuery.Plot, "i")));
            }

            if (!string.IsNullOrWhiteSpace(searchQuery.Actor))
            {
                filters.Add(builder.Regex(m => m.Actors, new MongoDB.Bson.BsonRegularExpression(searchQuery.Actor, "i")));
            }

            if (!string.IsNullOrWhiteSpace(searchQuery.Genre))
            {
                filters.Add(builder.Regex(m => m.Genres, new MongoDB.Bson.BsonRegularExpression(searchQuery.Genre, "i")));
            }

            if (filters.Count == 0)
            {
                response.Data = [];
                response.Count = 0;
                response.Message = "No query parameters provided.";
                return response;
            }

            var filter = builder.Or(filters);
            var results = await _movies.Find(filter).Limit(limit).ToListAsync();
            var count = await _utils.GetCountAsync(filter);

            response.Data = results;
            response.Count = count;
            response.Message = _utils.CreateServiceResponseMsg(count, limit);
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

}