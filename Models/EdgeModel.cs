namespace Appografie.Models
{
    public class EdgeModel
    {
        [System.Text.Json.Serialization.JsonPropertyName("source")]
        public required string Source { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("target")]
        public required string Target { get; init; }
      
    }
}
