using ArtTrainer.Models;

namespace ArtTrainer.Services
{
    public interface IGeminiService
    {
        Task<ArtExercise> GenerateExerciseAsync(string theme, string difficulty, string style);
        Task<ArtEvaluation> EvaluateArtworkAsync(string theme, string assignment, byte[] imageData, string difficulty, string style);
        Task<TrainingMaterials> GetTrainingMaterialsAsync(string theme, string style, string difficulty, string assignment);
    }
}