namespace LearningPlatform.Models
{
    public class SummarizerViewModel
    {
        public string InputText { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
    }

    public class SpinnerViewModel
    {
        public string InputText { get; set; } = string.Empty;
        public string SpunText { get; set; } = string.Empty;
        public List<string> GeneratedQuestions { get; set; } = new();
    }

    public class QuizViewModel
    {
        public Quiz Quiz { get; set; } = new();
        public Dictionary<int, string> UserAnswers { get; set; } = new();
        public int? Score { get; set; }
    }
}
