using Microsoft.AspNetCore.Mvc;
using MongoDBMinimalAPI.Models;
using MongoDBMinimalAPI.Models.Requests;
using MongoDBMinimalAPI.Models.Requests.Enums;
using MongoDBMinimalAPI.Services.BaseMongo;
using MongoDBMinimalAPI.MongoContext;
using MongoDBMinimalAPI.Services.MovieCrud;
using MongoDBMinimalAPI.Services.MovieFilter;
using MongoDBMinimalAPI.Services.MovieStats;
using MongoDBMinimalAPI.Serialisers;
using MongoDB.Bson.Serialization;
using System.Threading.RateLimiting;

// register serialisers
BsonSerializer.RegisterSerializer(typeof(decimal), new CustomDecimalSerializer());
BsonSerializer.RegisterSerializer(typeof(int?), new CustomIntSerializer());

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDBSettings"));

builder.Services.AddSingleton<IMongoContext, MongoContext>();

builder.Services.AddScoped<IBaseMongoService, BaseMongoService>();
builder.Services.AddScoped<IMovieFilterService, MovieFilterService>();
builder.Services.AddScoped<IMovieStatsService, MovieStatsService>();
builder.Services.AddScoped<IMovieCrudService, MovieCrudService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// global rate limiter
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter("global", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 30, // 30 requests per min
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 20
        }));

    options.RejectionStatusCode = 429;
});

var app = builder.Build();

app.UseRateLimiter();

// swagger config
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Movies API v1");
        options.RoutePrefix = string.Empty; // swagger at root
    });
}

// main movies group: /api/movies
var movies = app.MapGroup("/api/movies").WithTags("Movies");

// basic movie operations
movies.MapGet("/", async ([FromServices] IMovieCrudService service, [FromQuery] int limit) =>
    await service.GetAsync(limit));

movies.MapGet("/{id}", async ([FromServices] IMovieCrudService service, string id) =>
    await service.GetByIdAsync(id));

movies.MapGet("/page/{page}", async ([FromServices] IMovieCrudService service, int page, [FromQuery] int perPage) =>
    await service.GetSetOfMoviesAsync(page, perPage));

movies.MapGet("/genres", async ([FromServices] IMovieCrudService service, [FromQuery] string[]? genres, [FromQuery] int limit) =>
{
    return genres != null && genres.Length > 0 ? await service.GetMoviesInGenresAsync([.. genres], limit) : await service.GetAsync(limit);
});

movies.MapGet("/sort", async ([FromServices] IMovieCrudService service, [FromQuery] SortPropertyClass property, [FromQuery] SortOrderClass order, [FromQuery] int limit) =>
    await service.SortByQueryAsync(property, order, limit));

movies.MapGet("/{id}/short", async ([FromServices] IMovieCrudService service, string id) =>
    await service.ExcludeMovieDataAsync(id));


movies.MapPost("/", async ([FromServices] IMovieCrudService service, [FromBody] MovieRequest movie) =>
    await service.CreateAsync(movie));

movies.MapPut("/{id}/append/cast", async ([FromServices] IMovieCrudService service, string id, [FromQuery] string cast) =>
    await service.AppendToCastAsync(id, cast));

movies.MapPut("/{id}/edit/title", async ([FromServices] IMovieCrudService service, string id, [FromQuery] string title) =>
    await service.EditTitleAsync(id, title));

movies.MapPut("/{id}/movie", async ([FromServices] IMovieCrudService service, string id, [FromBody] MovieRequest movie) =>
    await service.EditMovieAsync(id, movie));

movies.MapDelete("/{id}", async ([FromServices] IMovieCrudService service, string id) =>
    await service.DeleteAsync(id));


// filters subgroup: /api/movies/filter
var filters = movies.MapGroup("/filter").WithTags("Movie Filters");

filters.MapGet("/{title}", async ([FromServices] IMovieFilterService service, string title, [FromQuery] int limit) =>
    await service.FilterByTitleAsync(title, limit));

filters.MapGet("/rating", async ([FromServices] IMovieFilterService service, [FromQuery] decimal rating, [FromQuery] ComparisonClass compare, [FromQuery] int limit) =>
    await service.FilterByRatingAsync(rating, compare, limit));

filters.MapGet("/rating/range", async ([FromServices] IMovieFilterService service, [FromQuery] decimal? from, [FromQuery] decimal? to, [FromQuery] int limit) =>
    await service.FilterByRatingRangeAsync(from, to, limit));

filters.MapGet("/year/range", async ([FromServices] IMovieFilterService service, [FromQuery] int? from, [FromQuery] int? to, [FromQuery] int limit) =>
    await service.FilterByYearRangeAsync(from, to, limit));

filters.MapPost("/search", async ([FromServices] IMovieFilterService service, [FromBody] FilterRequest searchQuery, [FromQuery] int limit) =>
    await service.SearchQueryAsync(searchQuery, limit));



// stats subgroup: /api/movies/stats
var stats = movies.MapGroup("/stats").WithTags("Movie Stats");

stats.MapGet("/year", async ([FromServices] IMovieStatsService service) =>
    await service.GetMovieCountPerYearAsync());

stats.MapGet("/average/{year}", async ([FromServices] IMovieStatsService service, int year) =>
    await service.GetAverageRatingByYearAsync(year));

stats.MapGet("/rating/grouped", async ([FromServices] IMovieStatsService service, int year, int? limit) =>
    await service.GetGroupedRatingsPerYearAsync(year, limit));

stats.MapGet("/rating/{year}", async ([FromServices] IMovieStatsService service, int year, int? limit) =>
    await service.GetRatingByYearStatsAsync(year, limit));

app.Run();