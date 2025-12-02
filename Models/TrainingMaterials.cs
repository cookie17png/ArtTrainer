using System.Text.Json.Serialization;

namespace ArtTrainer.Models
{
    public class TrainingMaterials
    {
        [JsonPropertyName("colorPalette")]
        public List<ColorPaletteItem> ColorPalette { get; set; } = new List<ColorPaletteItem>();

        [JsonPropertyName("aiTips")]
        public List<string> AITips { get; set; } = new List<string>();

        [JsonPropertyName("resources")]
        public List<Resource> Resources { get; set; } = new List<Resource>();

        [JsonPropertyName("pinterestQueries")]
        public List<string> PinterestQueries { get; set; } = new List<string>();

        [JsonPropertyName("additionalMaterials")]
        public List<string> AdditionalMaterials { get; set; } = new List<string>();

        [JsonPropertyName("estimatedTime")]
        public string EstimatedTime { get; set; } = string.Empty;
    }

    public class ColorPaletteItem
    {
        [JsonPropertyName("color")]
        public string Color { get; set; } = string.Empty;

        [JsonPropertyName("usage")]
        public string Usage { get; set; } = string.Empty;
    }

    public class Resource
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;
    }
}