using System.ComponentModel.DataAnnotations;

namespace ArtTrainer.Models
{
    public class UserSession
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string SessionId { get; set; } = string.Empty;

        public string? UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string DataType { get; set; } = string.Empty; // "exercise", "evaluation", "materials"

        [Required]
        public string JsonData { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddHours(24);

        // Навигационное свойство
        public virtual User? User { get; set; }
    }
}