using System.Text.Json.Serialization;

namespace ArtTrainer.Models
{
    public class ArtEvaluation
    {
        public int Id { get; set; } // Добавьте это

        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("themeRelevance")]
        public string ThemeRelevance { get; set; } = string.Empty;

        [JsonPropertyName("strengths")]
        public string Strengths { get; set; } = string.Empty;

        [JsonPropertyName("improvements")]
        public string Improvements { get; set; } = string.Empty;

        [JsonPropertyName("nextSteps")]
        public string NextSteps { get; set; } = string.Empty;

        [JsonPropertyName("enhancementTips")]
        public string EnhancementTips { get; set; } = string.Empty;

        [JsonPropertyName("detailedAnalysis")]
        public DetailedAnalysis? DetailedAnalysis { get; set; }

        [JsonPropertyName("criteriaScores")]
        public CriteriaScores? CriteriaScores { get; set; }

        [JsonPropertyName("isOffTopic")]
        public bool IsOffTopic { get; set; }

        [JsonPropertyName("isProfessionalLevel")]
        public bool IsProfessionalLevel { get; set; }

        // Добавьте эти свойства
        public string Theme { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class DetailedAnalysis
    {
        public int Id { get; set; }

        [JsonPropertyName("composition")]
        public string Composition { get; set; } = string.Empty;

        [JsonPropertyName("technique")]
        public string Technique { get; set; } = string.Empty;

        [JsonPropertyName("colorUsage")]
        public string ColorUsage { get; set; } = string.Empty;

        [JsonPropertyName("creativity")]
        public string Creativity { get; set; } = string.Empty;
    }

    public class CriteriaScores
    {
        public int Id { get; set; }

        [JsonPropertyName("themeRelevance")]
        public int ThemeRelevance { get; set; }

        [JsonPropertyName("composition")]
        public int Composition { get; set; }

        [JsonPropertyName("technique")]
        public int Technique { get; set; }

        [JsonPropertyName("color")]
        public int Color { get; set; }

        [JsonPropertyName("creativity")]
        public int Creativity { get; set; }
    }
}