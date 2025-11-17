namespace MongoDBMinimalAPI.Models.Responses;

public class PaginationResponse
{
    public List<Movie> Movies { get; set; } = [];
    public int CurrentPageNo { get; set; }
    public int TotalPagesCount { get; set; }
    public int MoviesPerPageCount { get; set; }
    public int TotalMoviesCount { get; set; }
}
