namespace Appografie.Models
{
    public record DataModel
    {
        [System.Text.Json.Serialization.JsonPropertyName("data")]
        public required object Data { get; init; }
    }
}
