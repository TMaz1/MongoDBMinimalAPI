using MongoDB.Driver;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.MongoContext;

namespace MongoDBMinimalAPI.Services.BaseMongo;

public class BaseMongoService(IMongoContext context) : IBaseMongoService
{
    private readonly IMongoCollection<Movie> _movies = context.Movies;
    protected const string LimitErrorMessage = "Limit cannot be undefined or 0.";
    
    // Returns the count of movie documents that match a filter
    public async Task<int> GetCountAsync(FilterDefinition<Movie> filter)
    {
        CountOptions opts = new() { Hint = "_id_" };
        return (int)await _movies.CountDocumentsAsync(filter, opts);
    }

    // Get a single movie by ID
    public async Task<Movie> GetMovieByIdAsync(string id)
    {
        var filter = Builders<Movie>.Filter.Eq(x => x.Id, id);
        return await _movies.Find(filter).FirstOrDefaultAsync();
    }


    // Creates a user-facing response message about retrieved documents
    public string CreateServiceResponseMsg(int count, int limit)
    {
        int retrieved = count < limit ? count : limit;
        return $"{retrieved} document(s) retrieved.";
    }
}