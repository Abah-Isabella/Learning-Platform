using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LearningPlatform.Data;
using LearningPlatform.Models;

namespace LearningPlatform.Controllers
{
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuizController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Take(int id)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .Include(q => q.Module)
                .FirstOrDefaultAsync(q => q.QuizId == id);

            if (quiz == null)
                return NotFound();

            var viewModel = new QuizViewModel { Quiz = quiz };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Take(int id, Dictionary<int, string> answers)
        {
            var quiz = await _context.Quizzes
                .Include(q => q.Questions)
                .Include(q => q.Module)
                .FirstOrDefaultAsync(q => q.QuizId == id);

            if (quiz == null)
                return NotFound();

            int score = 0;
            foreach (var question in quiz.Questions)
            {
                if (answers.TryGetValue(question.QuestionId, out var answer) &&
                    answer == question.CorrectAnswer)
                {
                    score++;
                }
            }

            var viewModel = new QuizViewModel
            {
                Quiz = quiz,
                UserAnswers = answers,
                Score = score
            };

            return View("Result", viewModel);
        }
    }
}