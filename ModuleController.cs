using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LearningPlatform.Data;
using LearningPlatform.Models;
using System.Threading.Tasks;

namespace LearningPlatform.Controllers
{
    public class ModulesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModulesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Details(int id)
        {
            var module = await _context.Modules
                .Include(m => m.Course)
                .Include(m => m.Quizzes)
                    .ThenInclude(q => q.Questions)
                .FirstOrDefaultAsync(m => m.ModuleId == id);

            if (module == null)
                return NotFound();

            return View(module);
        }
    }
}