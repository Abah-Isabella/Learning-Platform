using System.Collections.Generic;

namespace LearningPlatform.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<Module> Modules { get; set; } = new();
    }
}