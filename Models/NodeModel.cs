namespace Appografie.Models
{
    public record NodeModel
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public required string Id { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("label")]
        public required string Label { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("type")]
        public required string Type { get; init; }
    }
}
