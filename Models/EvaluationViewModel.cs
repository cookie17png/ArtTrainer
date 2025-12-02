using ArtTrainer.Models;

namespace ArtTrainer.Models
{
    public class EvaluationViewModel
    {
        public ArtEvaluation Evaluation { get; set; } = new ArtEvaluation();
        public string Theme { get; set; } = string.Empty;
        public string Assignment { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public string OriginalImageUrl { get; set; } = string.Empty;

        // НОВОЕ: Вспомогательные свойства для отображения
        public bool ShowOffTopicWarning => Evaluation?.IsOffTopic == true;

        public string ScoreClass => GetScoreClass();
        public string ScoreMessage => GetScoreMessage();

        // НОВОЕ: Метод для получения класса CSS в зависимости от оценки
        private string GetScoreClass()
        {
            var score = Evaluation?.Score ?? 0;
            return score >= 9 ? "excellent" :
                   score >= 7 ? "good" :
                   score >= 5 ? "average" : "poor";
        }

        // НОВОЕ: Метод для получения сообщения в зависимости от оценки
        private string GetScoreMessage()
        {
            if (Evaluation?.IsOffTopic == true)
                return "Работа не соответствует теме";

            var score = Evaluation?.Score ?? 0;
            return score >= 9 ? "Потрясающий результат!" :
                   score >= 7 ? "Хорошая работа!" :
                   score >= 5 ? "Неплохой результат!" : "Не сдавайся!";
        }

        // НОВОЕ: Метод для получения иконки в зависимости от оценки
        public string GetScoreIcon()
        {
            if (Evaluation?.IsOffTopic == true)
                return "warning";

            var score = Evaluation?.Score ?? 0;
            return score >= 9 ? "emoji_events" :
                   score >= 7 ? "star" :
                   score >= 5 ? "thumb_up" : "fitness_center";
        }

        // НОВОЕ: Метод для проверки наличия детального анализа
        public bool HasDetailedAnalysis =>
            Evaluation?.DetailedAnalysis != null &&
            !string.IsNullOrEmpty(Evaluation.DetailedAnalysis.Composition);

        // НОВОЕ: Метод для проверки наличия критериев оценки
        public bool HasCriteriaScores =>
            Evaluation?.CriteriaScores != null &&
            Evaluation.CriteriaScores.Composition > 0;
    }
}