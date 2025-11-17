namespace MongoDBMinimalAPI.Models.Requests;

public class FilterRequest {
    public string? Title { get; set; } = null;
    public string? Plot { get; set; } = null;
    public string? Actor { get; set; } = null;
    public string? Genre { get; set; } = null;
}