using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDBMinimalAPI.Models;

namespace MongoDBMinimalAPI.MongoContext;

public interface IMongoContext
{
    IMongoCollection<Movie> Movies { get; }
}

public class MongoContext : IMongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IOptions<MongoDBSettings> settings)
    {
        if (settings?.Value == null)
        {
            throw new ArgumentNullException(nameof(settings));
        }

        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);

        CreateIndexes();
    }

    public IMongoCollection<Movie> Movies => _database.GetCollection<Movie>("movies");

    private void CreateIndexes()
    {
        CreateYearIndex();
        CreateRatingIndex();
        CreateTitlePlotActorGenreIndex();
        CreateReleasedRatingCompoundIndex();
        CreateGenresIndex();
    }

    private void CreateYearIndex()
    {
        var yearIndex = Builders<Movie>.IndexKeys.Ascending(movie => movie.Year);
        var indexModel = new CreateIndexModel<Movie>(yearIndex);
        Movies.Indexes.CreateOne(indexModel);
    }

    private void CreateRatingIndex()
    {
        var ratingIndex = Builders<Movie>.IndexKeys.Ascending("Imdb.Rating");
        var indexModel = new CreateIndexModel<Movie>(ratingIndex);
        Movies.Indexes.CreateOne(indexModel);
    }

    private void CreateTitlePlotActorGenreIndex()
    {
        var existingIndexes = Movies.Indexes.List().ToList();
        bool hasTextIndex = existingIndexes.Any(i => i["key"].AsBsonDocument.Elements.Any(e => e.Name.StartsWith("_fts")));
        if (hasTextIndex) return; // Skip, text index already exists

        var titlePlotActorGenreIndex = Builders<Movie>.IndexKeys
            .Text(movie => movie.Title)
            .Text(movie => movie.Plot)
            .Text(movie => movie.Actors)
            .Text(movie => movie.Genres);

        var indexModel = new CreateIndexModel<Movie>(titlePlotActorGenreIndex,
        new CreateIndexOptions { Name = "title_plot_actor_genres_text_index" });
        Movies.Indexes.CreateOne(indexModel);
    }

    private void CreateReleasedRatingCompoundIndex()
    {
        var releasedRatingCompoundIndex = Builders<Movie>.IndexKeys
            .Ascending(movie => movie.Released)
            .Ascending("Imdb.Rating");

        var indexModel = new CreateIndexModel<Movie>(releasedRatingCompoundIndex);
        Movies.Indexes.CreateOne(indexModel);
    }

    private void CreateGenresIndex()
    {
        var genresIndex = Builders<Movie>.IndexKeys.Ascending(movie => movie.Genres);
        var indexModel = new CreateIndexModel<Movie>(genresIndex);
        Movies.Indexes.CreateOne(indexModel);
    }
}