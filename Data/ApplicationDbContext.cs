using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ArtTrainer.Models;

namespace ArtTrainer.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Artwork> Artworks { get; set; }
        public DbSet<ArtExercise> ArtExercises { get; set; }
        public DbSet<ArtEvaluation> ArtEvaluations { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Конфигурация UserProfile
            builder.Entity<UserProfile>(entity =>
            {
                entity.HasKey(up => up.Id);

                entity.HasOne(up => up.User)
                    .WithOne(u => u.Profile)
                    .HasForeignKey<UserProfile>(up => up.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(up => up.Bio)
                    .HasMaxLength(500);

                entity.Property(up => up.Location)
                    .HasMaxLength(100);

                entity.Property(up => up.Website)
                    .HasMaxLength(200);

                entity.Property(up => up.AvatarUrl)
                    .HasMaxLength(500)
                    .HasDefaultValue("/images/default-avatar.png");

                entity.Property(up => up.BannerUrl)
                    .HasMaxLength(500)
                    .HasDefaultValue("/images/default-banner.jpg");

                entity.Property(up => up.InstagramUrl)
                    .HasMaxLength(200);

                entity.Property(up => up.ArtStationUrl)
                    .HasMaxLength(200);

                entity.Property(up => up.DeviantArtUrl)
                    .HasMaxLength(200);

                entity.Property(up => up.PinterestUrl)
                    .HasMaxLength(200);

                entity.Property(up => up.PreferredStyle)
                    .HasMaxLength(50)
                    .HasDefaultValue("realism");

                entity.Property(up => up.PreferredDifficulty)
                    .HasMaxLength(50)
                    .HasDefaultValue("intermediate");

                entity.HasIndex(up => up.UserId)
                    .IsUnique();
            });

            // Конфигурация Artwork
            builder.Entity<Artwork>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.HasOne(a => a.User)
                    .WithMany(u => u.Artworks)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(a => a.Title)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(a => a.Description)
                    .HasMaxLength(500);

                entity.Property(a => a.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(a => a.Theme)
                    .HasMaxLength(100);

                entity.Property(a => a.Style)
                    .HasMaxLength(50);

                entity.Property(a => a.Difficulty)
                    .HasMaxLength(50);

                entity.HasIndex(a => a.UserId);
                entity.HasIndex(a => a.CreatedAt);
                entity.HasIndex(a => a.IsPublic);
            });

            // Конфигурация ArtExercise
            builder.Entity<ArtExercise>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Theme).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Assignment).IsRequired();
                entity.Property(e => e.Difficulty).HasMaxLength(50);
                entity.Property(e => e.Style).HasMaxLength(50);
            });

            // Конфигурация ArtEvaluation
            builder.Entity<ArtEvaluation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Theme).HasMaxLength(100);
                entity.Property(e => e.Difficulty).HasMaxLength(50);
                entity.Property(e => e.Style).HasMaxLength(50);

                // Настройка отношений для сложных объектов
                entity.OwnsOne(e => e.DetailedAnalysis, da =>
                {
                    da.Property(d => d.Composition).HasMaxLength(1000);
                    da.Property(d => d.Technique).HasMaxLength(1000);
                    da.Property(d => d.ColorUsage).HasMaxLength(1000);
                    da.Property(d => d.Creativity).HasMaxLength(1000);
                });

                entity.OwnsOne(e => e.CriteriaScores, cs =>
                {
                    cs.Property(c => c.ThemeRelevance);
                    cs.Property(c => c.Composition);
                    cs.Property(c => c.Technique);
                    cs.Property(c => c.Color);
                    cs.Property(c => c.Creativity);
                });
            });

            // Конфигурация UserSession
            builder.Entity<UserSession>(entity =>
            {
                entity.HasKey(us => us.Id);

                entity.Property(us => us.SessionId)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(us => us.DataType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(us => us.JsonData)
                    .IsRequired();

                entity.HasIndex(us => us.SessionId);
                entity.HasIndex(us => us.UserId);
                entity.HasIndex(us => us.ExpiresAt);
            });
        }
    }
}