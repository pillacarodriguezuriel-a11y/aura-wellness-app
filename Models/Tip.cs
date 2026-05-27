using System.Text.Json.Serialization;

namespace AuraWellness.Models
{
    public class Tip
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty; // "sueño" | "ejercicio" | "nutrición" | "estrés" | "hidratación"

        [JsonPropertyName("difficulty")]
        public string Difficulty { get; set; } = string.Empty; // "principiante" | "intermedio" | "avanzado"

        [JsonPropertyName("timeToReadMinutes")]
        public int TimeToReadMinutes { get; set; } = 2;
    }
}
