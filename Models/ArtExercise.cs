using System.Text.Json;
using System.Text.Json.Serialization;

namespace ArtTrainer.Models
{
    public class ArtExercise
    {
        public int Id { get; set; } // Добавьте это

        [JsonPropertyName("assignment")]
        public string Assignment { get; set; } = string.Empty;

        [JsonPropertyName("tips")]
        public JsonElement Tips { get; set; }

        [JsonIgnore]
        public string TipsText
        {
            get
            {
                if (Tips.ValueKind == JsonValueKind.String)
                {
                    return Tips.GetString() ?? string.Empty;
                }
                else if (Tips.ValueKind == JsonValueKind.Array)
                {
                    var tipsList = new List<string>();
                    foreach (var tip in Tips.EnumerateArray())
                    {
                        if (tip.ValueKind == JsonValueKind.String)
                        {
                            tipsList.Add(tip.GetString() ?? string.Empty);
                        }
                    }
                    return string.Join("\n", tipsList.Where(t => !string.IsNullOrEmpty(t)));
                }
                return string.Empty;
            }
        }

        public string Theme { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}