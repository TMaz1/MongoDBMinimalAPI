namespace MongoDBMinimalAPI.Models.Responses;

public class ServiceResponse<T>
    {
        public T? Data { get; set; }
        public int? Count { get; set; }
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
    }