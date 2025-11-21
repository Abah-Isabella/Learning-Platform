using System.Collections.Generic;

namespace LearningPlatform.Models
{
    public class Module
    {
        public int ModuleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public List<Quiz> Quizzes { get; set; } = new();
    }
}