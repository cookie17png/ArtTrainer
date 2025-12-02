namespace ArtTrainer.Models
{
    public class ProfileViewModel
    {
        public UserProfile Profile { get; set; } = new UserProfile();
        public List<Artwork> RecentArtworks { get; set; } = new List<Artwork>();
        public Dictionary<string, int> Stats { get; set; } = new Dictionary<string, int>();
    }
}