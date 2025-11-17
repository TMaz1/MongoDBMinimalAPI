using MongoDB.Driver;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Models.Responses;

namespace MongoDBMinimalAPI.Services.MovieCrud;

public interface IMovieCrudService
{
    Task<ServiceResponse<List<Movie>>> GetAsync(int limit);
    Task<ServiceResponse<Movie>> GetByIdAsync(string id);
    Task<ServiceResponse<PaginationResponse>> GetSetOfMoviesAsync(int page, int limit);
    Task<ServiceResponse<List<Movie>>> GetMoviesInGenresAsync(List<string> genres, int limit);
    Task<ServiceResponse<List<Movie>>> SortByQueryAsync(SortPropertyClass property, SortOrderClass order, int limit);
    Task<MovieTrimResponse> ExcludeMovieDataAsync(string id);

    Task<ServiceResponse<Movie>> CreateAsync(MovieRequest movieRequest);
    Task<ServiceResponse<Movie>> AppendToCastAsync(string id, string actor);
    Task<ServiceResponse<Movie>> EditTitleAsync(string id, string newTitle);
    Task<ServiceResponse<Movie>> EditMovieAsync(string id, MovieRequest updatedMovie);
    Task<ServiceResponse<DeleteResult>> DeleteAsync(string id);
}