using Microsoft.AspNetCore.Mvc;
using LearningPlatform.Models;
using LearningPlatform.Services;

namespace LearningPlatform.Controllers
{
    public class AIToolsController : Controller
    {
        private readonly AIService _aiService;

        public AIToolsController(AIService aiService)
        {
            _aiService = aiService;
        }

        [HttpGet]
        public IActionResult Summarizer()
        {
            return View(new SummarizerViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Summarizer(SummarizerViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.InputText))
            {
                model.Summary = await _aiService.SummarizeText(model.InputText);
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Spinner()
        {
            return View(new SpinnerViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Spinner(SpinnerViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.InputText))
            {
                model.SpunText = await _aiService.SpinText(model.InputText);
                model.GeneratedQuestions = await _aiService.GenerateQuestions(model.InputText);
            }
            return View(model);
        }
    }
}