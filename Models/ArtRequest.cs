namespace ArtTrainer.Models
{
    public class ArtRequest
    {
        public string Theme { get; set; } = string.Empty;
        public string Difficulty { get; set; } = "beginner";
        public string Style { get; set; } = "realism";
    }
}