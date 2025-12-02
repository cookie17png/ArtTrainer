using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ArtTrainer.Models
{
    public class User : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string DisplayName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual UserProfile Profile { get; set; } = null!;
        public virtual ICollection<Artwork> Artworks { get; set; } = new List<Artwork>();
        public virtual ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    }

    // Остальной код UserProfile и Artwork остается без изменений...
    public class UserProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [StringLength(500)]
        public string Bio { get; set; } = string.Empty;

        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Url]
        [StringLength(200)]
        public string Website { get; set; } = string.Empty;

        [StringLength(500)]
        public string AvatarUrl { get; set; } = "/images/default-avatar.png";

        [StringLength(500)]
        public string BannerUrl { get; set; } = "/images/default-banner.jpg";

        // Социальные сети
        [Url]
        [StringLength(200)]
        public string InstagramUrl { get; set; } = string.Empty;

        [Url]
        [StringLength(200)]
        public string ArtStationUrl { get; set; } = string.Empty;

        [Url]
        [StringLength(200)]
        public string DeviantArtUrl { get; set; } = string.Empty;

        [Url]
        [StringLength(200)]
        public string PinterestUrl { get; set; } = string.Empty;

        // Статистика
        public int TotalArtworks { get; set; }
        public int CompletedExercises { get; set; }
        public int TotalPracticeHours { get; set; }

        // Настройки
        [StringLength(50)]
        public string PreferredStyle { get; set; } = "realism";

        [StringLength(50)]
        public string PreferredDifficulty { get; set; } = "intermediate";

        public bool ShowProgressPublic { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual User User { get; set; } = null!;
    }

    public class Artwork
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(100)]
        public string Theme { get; set; } = string.Empty;

        [StringLength(50)]
        public string Style { get; set; } = string.Empty;

        [StringLength(50)]
        public string Difficulty { get; set; } = string.Empty;

        public int? EvaluationScore { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        public string? EvaluationFeedback { get; set; }

        public bool IsPublic { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public virtual User User { get; set; } = null!;
    }
}