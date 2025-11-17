using MongoDB.Driver;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Models.Responses;

namespace MongoDBMinimalAPI.Services.BaseMongo;

public interface IBaseMongoService
{
    Task<int> GetCountAsync(FilterDefinition<Movie> filter);
    Task<Movie> GetMovieByIdAsync(string id);
    string CreateServiceResponseMsg(int count, int limit);
}