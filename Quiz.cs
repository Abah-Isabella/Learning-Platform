using System.Collections.Generic;

namespace LearningPlatform.Models
{
    public class Quiz
    {
        public int QuizId { get; set; }
        public string Title { get; set; } = string.Empty;

        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
        public List<Question> Questions { get; set; } = new();
    }
}