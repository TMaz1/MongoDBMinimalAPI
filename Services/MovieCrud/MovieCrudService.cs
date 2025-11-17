using System.Globalization;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDBMinimalAPI.Constants;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Models.Responses;
using MongoDBMinimalAPI.Services.BaseMongo;
using MongoDBMinimalAPI.MongoContext;

namespace MongoDBMinimalAPI.Services.MovieCrud;

public class MovieCrudService(IMongoContext context, IBaseMongoService utils) : IMovieCrudService
{
    private readonly IMongoCollection<Movie> _movies = context.Movies;
    private readonly IBaseMongoService _utils = utils;

    
    // Returns all movies with a specified limit
    public async Task<ServiceResponse<List<Movie>>> GetAsync(int limit)
    {
        var response = new ServiceResponse<List<Movie>>();
        var filter = Builders<Movie>.Filter.Empty;
        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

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


    // Returns a movie by its ID
    public async Task<ServiceResponse<Movie>> GetByIdAsync(string id)
    {
        var response = new ServiceResponse<Movie>();

        try
        {
            response.Data = await _utils.GetMovieByIdAsync(id);
            response.Count = response.Data is not null ? 1 : 0;
            response.Message = $"{response.Count} document(s) retrieved.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Returns a paginated list of movies
    public async Task<ServiceResponse<PaginationResponse>> GetSetOfMoviesAsync(int page, int limit)
    {
        var response = new ServiceResponse<PaginationResponse>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            var filter = Builders<Movie>.Filter.Empty;
            var totalResults = await _movies.CountDocumentsAsync(filter);
            var pageCount = Math.Ceiling(totalResults / (float)limit);

            var movies = await _movies
                .Find(filter)
                .Skip((page - 1) * limit)
                .Limit(limit)
                .SortByDescending(m => m.Released)
                .ToListAsync();

            response.Data = new PaginationResponse
            {
                Movies = movies,
                CurrentPageNo = page,
                TotalPagesCount = (int)pageCount,
                MoviesPerPageCount = limit,
                TotalMoviesCount = (int)totalResults
            };

            int count = (int)totalResults;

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



    // Retrieves movies that belong to any of the specified genres
    public async Task<ServiceResponse<List<Movie>>> GetMoviesInGenresAsync(List<string> genres, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            var formattedGenres = genres.Select(genre => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(genre.ToLower())).ToList();
            var filter = Builders<Movie>.Filter.AnyIn("genres", formattedGenres);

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

    // Returns only limited movie data (Title, Plot, Year) for the specified movie ID
    public async Task<MovieTrimResponse> ExcludeMovieDataAsync(string id)
    {
        var filter = Builders<Movie>.Filter.Eq(x => x.Id, id);

        return await _movies
            .Find(filter)
            .Project(r => new MovieTrimResponse()
            {
                Title = r.Title,
                Plot = r.Plot,
                Year = r.Year,
            })
            .FirstOrDefaultAsync();
    }

    // Returns movies sorted by a specified property and order
    public async Task<ServiceResponse<List<Movie>>> SortByQueryAsync(SortPropertyClass property, SortOrderClass order, int limit)
    {
        var response = new ServiceResponse<List<Movie>>();

        try
        {
            if (limit <= 0)
            {
                throw new ArgumentException(ServiceConstants.LimitErrorMessage);
            }

            // map enum to actual MongoDB field name
            var propertyMap = new Dictionary<SortPropertyClass, string>
            {
                { SortPropertyClass.Title, "title" },
                { SortPropertyClass.Plot, "plot" },
                { SortPropertyClass.Year, "year" },
                { SortPropertyClass.Released, "released" },
                { SortPropertyClass.Rating, "imdb.rating" } // handle nested field
            };

            var propertyName = propertyMap[property];
            int sortOrder = (int)order;
            var sortDefinition = new BsonDocument(propertyName, sortOrder);
            var filter = Builders<Movie>.Filter.Empty;

            var results = await _movies
                .Find(filter)
                .Sort(sortDefinition)
                .Limit(limit)
                .ToListAsync();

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

    // Creates a new movie entry in the database
    public async Task<ServiceResponse<Movie>> CreateAsync(MovieRequest movieRequest)
    {
        var response = new ServiceResponse<Movie>();

        try
        {
            var movie = MovieRequest.ToMovie(movieRequest);

            await _movies.InsertOneAsync(movie);
            if (string.IsNullOrEmpty(movie?.Id))
            {
                throw new InvalidOperationException("Movie could not be created.");
            }

            response.Data = await _utils.GetMovieByIdAsync(movie.Id);
            response.Count = 1;
            response.Message = "Movie successfully created.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Deletes a movie by its ID
    public async Task<ServiceResponse<DeleteResult>> DeleteAsync(string id)
    {
        var response = new ServiceResponse<DeleteResult>();

        try
        {
            var filter = Builders<Movie>.Filter.Eq(x => x.Id, id);
            var result = await _movies.DeleteOneAsync(filter);

            response.Data = result;
            response.Count = (int?)result.DeletedCount ?? 0;

            var movie = await _utils.GetMovieByIdAsync(id);

            string message = (result.DeletedCount > 0) ? $"Movie with ID '{id}' successfully deleted." : $"No movie found with ID '{id}'.";
            response.Message = message;
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Updates the title of a movie by its ID
    public async Task<ServiceResponse<Movie>> EditTitleAsync(string id, string newTitle)
    {
        var response = new ServiceResponse<Movie>();

        try
        {
            var filter = Builders<Movie>.Filter.Eq(x => x.Id, id);
            var oldMovie = await _utils.GetMovieByIdAsync(id) ?? throw new Exception($"Movie with ID '{id}' not found.");

            var update = Builders<Movie>.Update.Set(movie => movie.Title, newTitle);
            await _movies.UpdateOneAsync(filter, update);

            response.Data = await _utils.GetMovieByIdAsync(id);
            response.Count = 1;
            response.Message = $"Movie title updated from '{oldMovie.Title}' to '{newTitle}'.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Appends an actor name to the cast list of a movie
    public async Task<ServiceResponse<Movie>> AppendToCastAsync(string id, string actor)
    {
        var response = new ServiceResponse<Movie>();

        try
        {
            var filter = Builders<Movie>.Filter.Eq(x => x.Id, id);
            var update = Builders<Movie>.Update.AddToSet("cast", actor);
            await _movies.UpdateOneAsync(filter, update);

            response.Data = await _utils.GetMovieByIdAsync(id);
            response.Count = 1;
            response.Message = $"Actor {actor} successfully added.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    // Edits an existing movie (except ID)
    public async Task<ServiceResponse<Movie>> EditMovieAsync(string id, MovieRequest updatedMovie)
    {
        var response = new ServiceResponse<Movie>();

        try
        {

            var oldMovie = await _utils.GetMovieByIdAsync(id) ?? throw new Exception($"Movie with ID '{id}' not found.");

            var newMovie = new Movie
            {
                Id = oldMovie.Id,
                Title = updatedMovie.Title ?? oldMovie.Title,
                Plot = updatedMovie.Plot ?? oldMovie.Plot,
                Actors = updatedMovie.Actors ?? oldMovie.Actors,
                Genres = updatedMovie.Genres ?? oldMovie.Genres,
                Year = updatedMovie.Year ?? oldMovie.Year,
                Released = updatedMovie.Released ?? oldMovie.Released,
                Imdb = new Imdb
                {
                    Rating = updatedMovie.Rating ?? oldMovie.Imdb?.Rating ?? 0,
                    Votes = updatedMovie.Votes ?? oldMovie.Imdb?.Votes ?? 0
                }
            };

            await _movies.ReplaceOneAsync(x => x.Id == id, newMovie);
            response.Data = await _utils.GetMovieByIdAsync(id);
            response.Count = 1;
            response.Message = $"Movie with Id '{id}' successfully updated.";
        }
        catch (Exception ex)
        {
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }
}